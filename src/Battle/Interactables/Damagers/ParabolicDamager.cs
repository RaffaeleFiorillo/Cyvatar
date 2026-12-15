using Cyvatar.src.GameScenes;
using Cyvatar.src.Utils.Movement;
using Microsoft.Xna.Framework;
using System;


namespace Cyvatar.src.Battle.Interactables.Damagers
{
    public enum ParabolicProjectileState
    {
        GoingUp,
        MaxAltitude,
        GoingDown,
        AtDestination
    }

    public abstract class ParabolicDamager : TargetDamager
    {
        #region Properties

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
        protected ParabolicDamager(Vector2 initialCoo, float damage, float speed, int wY, OriginType origin) : base(origin, damage, wY, 4-wY)
        {
            Vector2 coo = new Vector2(initialCoo.X, initialCoo.Y + 50);
            SetRandomFieldDestination(wY);
            Movement = new ParabolicMovementManager(coo, Destination, speed);

            // ATTENTION!!! Remember to Set the Danger Zone to False when the projectile no longer exists.
            BattleField.SetDangerZone(DestinationX, DestinationY, true);
        }

        public override void Draw()
        {
            GraphicManager.Screen.Draw(GetImage(), Coo, Color.White);
        }
    }
}