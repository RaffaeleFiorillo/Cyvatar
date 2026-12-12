using Cyvatar.src.GameScenes;
using Cyvatar.src.Utils;
using Microsoft.Xna.Framework;
using System;
using System.Diagnostics;

namespace Cyvatar.src.Battle.Weapons
{
    public enum ParabolicProjectileState
    {
        GoingUp,
        MaxAltitude,
        GoingDown,
        AtDestination
    }

    public abstract class ParabolicProjectile : Damager
    {
        #region Properties

        private const float _gForce = 980f;
        protected Vector2 Destination;
        protected int DestinationX;
        protected int DestinationY;
        protected Vector2 Speed;  // Speed of the 

        protected ParabolicProjectileState State
        {
            get
            {
                // Debug.WriteLine(Vector2.Distance(Coo, Destination));
                // Projectile reached destination
                if (Vector2.Distance(Coo, Destination) <= 40)
                    return ParabolicProjectileState.AtDestination;

                // Projectile reached maximum altitude
                if (Math.Abs(Speed.Y) <= 1f)
                    return ParabolicProjectileState.MaxAltitude;

                // Projectile is going down
                if (Speed.Y > 0.02f)
                    return ParabolicProjectileState.GoingDown;

                // Projectile is going up
                return ParabolicProjectileState.GoingUp;
            }
        }

        #endregion Properties

        /// <summary>
        /// 
        /// </summary>
        /// <param name="initialCoo">Starting position of the projectile</param>
        /// <param name="damage">Damage dealt in case the projectile hits a warrior on the target cell.</param>
        /// <param name="speed">Vectorial Speed of the projectile.</param>
        /// <param name="wY">Warrior's Cell Y coordinate on the BattleField Grid.</param>
        /// <param name="origin">Informs if the damager is on the player or enemy side.</param>
        protected ParabolicProjectile(Vector2 initialCoo, float damage, float speed, int wY, OriginType origin) : base(origin, damage, 4-wY)
        {
            Coo = new Vector2(initialCoo.X, initialCoo.Y + 50);
            SetRandomFieldDestination(wY);

            // ATTENTION!!! Remember to Set the Danger Zone to False when the projectile no longer exists.
            BattleField.SetDangerZone(DestinationX, DestinationY, true);

            // Speed = new Vector2(speed, GetInitialVerticalSpeed(initialCoo, Destination, speed));
            Speed = GetInitialVelocity(initialCoo, Destination, speed);
            // Debug.WriteLine($"Speed: {Speed} | Destination: {Destination}");
        }

        private void SetRandomFieldDestination(int y)
        {
            DestinationX = Utils.Random.RandInt(5);
            DestinationY = y;
            
            Destination = FieldCell.GetCellCenterCoo(DestinationX, y);
        }

        /// <summary>
        /// Calculates the required vertial speed of the projectile in order for it to go from the initial position to the final position.
        /// </summary>
        /// <param name="initialCoo">Coordinates of the point where the projectyle starts</param>
        /// <param name="destination">Coordinates of the point where the projectyle ends.</param>
        /// <param name="hSpeed">Horizontal speed of the projectyle</param>
        /// <returns>The initial Vertical Speed of the projectile.</returns>
        private float GetInitialVerticalSpeed(Vector2 initialCoo, Vector2 destination, float hSpeed)
        {
            float distanceX = destination.X - initialCoo.X;
            float distanceY = destination.Y - initialCoo.Y;

            float time = distanceX / hSpeed;

            return -(distanceY - 0.5f * _gForce * time * time) / time;
        }

        /// <summary>
        /// Calculates the required speed for the lower parabolic trajectory of the projectile. 
        /// To select the higher trajectory, use + MathF.Sqrt(discriminant) instead of -.
        /// Note: speed must be high enough to reach the destination. Otherwise, the discriminant will be negative.
        /// </summary>
        /// <param name="initialCoo">Coordinates of the point where the projectyle starts</param>
        /// <param name="destination">Coordinates of the point where the projectyle ends.</param>
        /// <param name="speed">Vectorial speed of the projectile.</param>
        /// <returns>A Speed Vector for a parabolic trajectory.</returns>
        private Vector2 GetInitialVelocity(Vector2 initialCoo, Vector2 destination, float speed)
        {
            float gravity = 980f;

            float dx = destination.X - initialCoo.X;
            float dy = destination.Y - initialCoo.Y;

            float a = gravity * gravity / 4f;
            float b = -(speed * speed - gravity * dy);
            float c = dx * dx + dy * dy;

            float discriminant = b * b - 4f * a * c;

            if (discriminant < 0)
                return Vector2.Zero; // Target unreachable

            float tSquared = (-b + System.MathF.Sqrt(discriminant)) / (2f * a);

            float time = System.MathF.Sqrt(tSquared);

            float vx = dx / time;
            float vy = (dy - 0.5f * gravity * tSquared) / time;

            return new Vector2(vx, vy);
        }

        public override void Update()
        {
            Coo += Speed * GameScene.dt;
            Speed.Y += _gForce * GameScene.dt;
        }

        public override void Draw()
        {
            GraphicManager.Screen.Draw(GetImage(), Coo, Color.White);
        }
    }
}
