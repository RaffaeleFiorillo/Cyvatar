using Cyvatar.src;
using Cyvatar.src.GameScenes;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Cyvatar.src.Utils.Animations;


namespace Cyvatar.src.Battle.Animations
{
    public abstract class ParticleExplosionAnimation : Animation
    {
        private class Particle
        {
            public Vector2 Position;
            public Vector2 Velocity;
            public Color Color;
            public float Size;
            public float Lifetime;
            public float Age;
        }

        private Vector2 Coo;
        private readonly List<Particle> _particles = new();
        private readonly float _duration;
        private readonly float _size;

        private float _elapsed;

        public bool Finished => _elapsed >= _duration;

        protected Color[] Colors;

        public ParticleExplosionAnimation(Vector2 position, float duration, float size, Color[] colors)
        {
            Coo = position;
            _duration = MathF.Max(duration, 0.01f);
            _size = MathF.Max(size, 1f);
            Colors = colors;

            CreateParticles(position);
        }

        private void CreateParticles(Vector2 position)
        {
            int particleCount = (int)Math.Clamp(_size * 0.8f, 20f, 200f);

            for (int i = 0; i < particleCount; i++)
            {
                float angle = Random.Shared.NextSingle() * MathF.PI * 2f;

                // Randomized particle speed.
                float speed = _size *
                    Random.Shared.NextSingle() *
                    (1.5f / _duration);

                Vector2 velocity = new Vector2(
                    MathF.Cos(angle),
                    MathF.Sin(angle)
                ) * speed;

                float lifetime = _duration *
                    (0.55f + Random.Shared.NextSingle() * 0.45f);

                float particleSize = 2f +
                    Random.Shared.NextSingle() * (_size * 0.06f);

                _particles.Add(new Particle
                {
                    Position = position,
                    Velocity = velocity,
                    Color = Colors[Random.Shared.Next(Colors.Length)],
                    Size = particleSize,
                    Lifetime = lifetime,
                    Age = 0f
                });
            }
        }

        public override void UpdateCoordinates(Vector2 coo)
        {
            Coo = coo;
        }

        public override void Reset()
        {
            _elapsed = 0;
            CreateParticles(Coo);
        }

        public override void Update()
        {
            _elapsed += GameScene.dt;

            foreach (Particle particle in _particles)
            {
                if (particle.Age >= particle.Lifetime)
                    continue;

                particle.Age += GameScene.dt;

                // Move particle.
                particle.Position += particle.Velocity * GameScene.dt;

                // Gradually slow particles down.
                particle.Velocity *= MathF.Pow(0.96f, GameScene.dt * 60f);
            }
        }

        public override void Draw()
        {
            foreach (Particle particle in _particles)
            {
                if (particle.Age >= particle.Lifetime)
                    continue;

                float progress = particle.Age / particle.Lifetime;

                // Fade out during the particle's lifetime.
                float alpha = 1f - progress;

                // Shrink particles as they disappear.
                float currentSize = particle.Size * (1f - progress * 0.7f);

                Color color = particle.Color * alpha;

                Rectangle destination = new Rectangle(
                    (int)(particle.Position.X - currentSize / 2f),
                    (int)(particle.Position.Y - currentSize / 2f),
                    Math.Max(1, (int)currentSize),
                    Math.Max(1, (int)currentSize)
                );

                GraphicManager.DrawRectangle(destination,color);
            }
        }

        public override void Dispose()
        {
        }
    }
}