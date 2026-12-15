using Cyvatar.src.GameScenes;
using Cyvatar.src.Utils.Animations;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;


namespace Cyvatar.src.Battle.Animations
{
    public abstract class MagicSummonAnimation : Animation
    {
        protected class Particle
        {
            public Vector2 Position;
            public Vector2 Velocity;
            public int Size;
            public Color Color;
        }

        #region Properties

        protected readonly List<Color> ParticleColors;
        protected readonly List<Particle> _particles = new();

        protected float _spawnTimer;
        protected const float _spawnInterval = 0.025f;

        public Vector2 Center { get; set; }

        // Settings
        public const float ParticleSpeed = 150f;
        public const float MinSpawnDistance = 30f;
        public const float MaxSpawnDistance = 120f;
        public const int MinParticleSize = 1;
        public const int MaxParticleSize = 5;

        public readonly float MaxRadius = 20f;
        public const float RadiusGrowthPerParticle = 0.35f;

        public float Radius { get; private set; } = 1f;

        public new bool HasEnded => Radius >= MaxRadius && _particles.Count == 0;

        #endregion Properties

        public MagicSummonAnimation(Vector2 center, List<Color> particleColors, float maxRadius=20f)
        {
            Center = center;
            ParticleColors = particleColors;
            MaxRadius = maxRadius;
            // new List<Color> { Color.Blue, Color.Azure, Color.White }
        }

        #region Methods

        protected virtual void SpawnParticle()
        {
            float angle = (float)(Utils.Random.RandDouble() * Math.PI * 2);

            float distance = MinSpawnDistance + (float)Utils.Random.RandDouble() * (MaxSpawnDistance - MinSpawnDistance);

            Vector2 offset = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * distance;

            Particle particle = new Particle
            {
                Position = Center + offset,
                Velocity = Vector2.Zero,
                Size = Utils.Random.RandRange(MinParticleSize, MaxParticleSize + 1),
                Color = GetRandomColor()
            };

            _particles.Add(particle);
        }

        protected virtual Color GetRandomColor()
        {
            return Utils.Random.ChooseRandom(ParticleColors);
        }

        public override void UpdateCoordinates(Vector2 coo) { }

        public override void Reset()
        {
            Radius = 1f;
            _particles.Clear();
        }

        public override void Update()
        {
            // Spawn particles until the radius reaches its maximum value.
            if (Radius < MaxRadius)
            {
                _spawnTimer += BattleScene.dt;

                while (_spawnTimer >= _spawnInterval)
                {
                    _spawnTimer -= _spawnInterval;
                    SpawnParticle();
                }
            }

            // Update existing particles.
            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                Particle particle = _particles[i];

                Vector2 toCenter = Center - particle.Position;
                float distance = toCenter.Length();

                float movement = ParticleSpeed * BattleScene.dt;

                if (distance <= movement || distance <= 0.001f)
                {
                    _particles.RemoveAt(i);

                    // Every converging particle makes the fireball grow.
                    Radius = Math.Min(Radius + RadiusGrowthPerParticle, MaxRadius);
                }
                else
                {
                    particle.Position += Vector2.Normalize(toCenter) * movement;
                }
            }
        }

        public override void Draw()
        {
            // Draw the growing central fireball.
            // GraphicManager.DrawFilledCircle(Center, Radius, CircleColor);

            for (int i = 0; i <= 10; i++)
            {
                GraphicManager.DrawCircle(
                    Center + new Vector2(-Utils.Random.RandInt((int)(Radius * 1)), -Utils.Random.RandInt((int)(Radius * 1))),
                    10,
                    Utils.Random.ChooseRandom(ParticleColors)
                );
            }

            // Draw converging particles.
            foreach (Particle particle in _particles)
            {
                Rectangle rectangle = new Rectangle(
                    (int)particle.Position.X,
                    (int)particle.Position.Y,
                    particle.Size,
                    particle.Size
                );

                GraphicManager.DrawRectangle(rectangle, particle.Color);
            }

        }

        public override void Dispose() { }

        #endregion
    }
}