using Cyvatar.src.GameScenes;
using Microsoft.Xna.Framework;
using System;
using System.Diagnostics;


namespace Cyvatar.src.Utils.Movement
{
    public class OrbitingMovement : MovementManager
    {
        protected float _elapsed;
        protected float _duration;

        protected float _initialRadius;
        protected float _initialAngle;
        protected float _totalRotation;

        protected Vector2 Destination;

        protected const float TWO_PI = MathF.PI * 2f;

        public OrbitingMovement(Vector2 coo, Vector2 destination, float vectorialSpeed, float rotations=3) : base(coo, Vector2.Zero)
        {
            Destination = destination;
            // Calculate the initial distance and angle relative to destination.
            Vector2 offset = coo - destination;

            _initialRadius = offset.Length();
            _initialAngle = MathF.Atan2(offset.Y, offset.X);

            // Number of complete rotations.
            _totalRotation = TWO_PI * rotations;

            // Speed determines approximately how long the projectile travels.
            _duration = _initialRadius / vectorialSpeed;
            _duration = MathF.Max(_duration, 0.01f);
        }

        public override void Update()
        {
            _elapsed += GameScene.dt;

            float progress = Math.Clamp(_elapsed / _duration, 0f, 1f);

            // Shrink the orbit radius.
            float radius = _initialRadius * MathF.Pow(1f - progress, 2f);

            // Rotate around the destination.
            float angle = _initialAngle + _totalRotation * progress;

            // Calculate the new position.
            Coo = Destination + new Vector2(MathF.Cos(angle) * radius, MathF.Sin(angle) * radius);

            // Ensure the projectile ends exactly at the destination.
            if (progress >= 10f) Coo = Destination;
        }
    }
}
