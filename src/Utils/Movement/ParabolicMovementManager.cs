using Cyvatar.src.GameScenes;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cyvatar.src.Utils.Movement
{
    public class ParabolicMovementManager : MovementManager
    {
        public ParabolicMovementManager(Vector2 coo, Vector2 destination, float vectorialSpeed) : base(coo, GetInitialVelocity(coo, destination, vectorialSpeed))
        {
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
        private static Vector2 GetInitialVelocity(Vector2 initialCoo, Vector2 destination, float speed)
        {
            float dx = destination.X - initialCoo.X;
            float dy = destination.Y - initialCoo.Y;

            float a = _gForce * _gForce / 4f;
            float b = -(speed * speed - _gForce * dy);
            float c = dx * dx + dy * dy;

            float discriminant = b * b - 4f * a * c;

            if (discriminant < 0)
                return Vector2.Zero; // Target unreachable

            float tSquared = (-b + MathF.Sqrt(discriminant)) / (2f * a);

            float time = MathF.Sqrt(tSquared);

            float vx = dx / time;
            float vy = (dy - 0.5f * _gForce * tSquared) / time;

            return new Vector2(vx, vy);
        }

        public override void Update()
        {
            Coo += Speed * GameScene.dt;
            Speed.Y += _gForce * GameScene.dt;
        }
    }
}
