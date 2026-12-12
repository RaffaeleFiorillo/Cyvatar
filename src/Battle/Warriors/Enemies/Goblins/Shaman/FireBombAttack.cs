using Cyvatar.src.Battle.Effects;
using Cyvatar.src.Battle.Weapons;
using Cyvatar.src.GameScenes;
using Cyvatar.src.Utils.Animations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Cyvatar.src.Battle.Animations;
using System.IO;
using System.Reflection.Metadata.Ecma335;


namespace Cyvatar.src.Battle.Warriors.Enemies.Goblins.Shaman
{
    public class FireBombAttack : Attack
    {
        private bool _hasAttacked = false;

        private SpellAnimation Animation;

        public FireBombAttack(Vector2 goblinCoo, float imageScale) : base(2)
        {
            Animation = new SpellAnimation(goblinCoo, imageScale);
        }

        public override void UpdateCoordinates(Vector2 coo)
        {
            Animation.UpdateCoordinates(coo);
        }

        public override void Reset()
        {
            base.Reset();
            Animation.Reset();
            _hasAttacked = false;
        }

        public override void Update(Enemy enemy)
        {
            HasEnded = Animation.HasEnded;

            // If the animation is in Launching State, if the spear hasn't been thrown yet, it throws it
            if (Animation.State == SpellAnimation.AnimationState.Launching && !_hasAttacked)
            {
                // Adds the FireBomb to the list of damagers in the Battle Field
                BattleField.Damagers.Add(new FireBomb(Animation.FireBombCoo, enemy.Y));
                _hasAttacked = true;  // inform that the spear has been thrown
            }

            Animation.Update();
        }

        public override void Draw()
        {
            Animation.Draw();
        }

        public override void Dispose()
        {
            Animation?.Dispose();
        }
    }


    public class FireBomb : ParabolicProjectile
    {
        private static Texture2D Image;
        private const float _speed = 1400;  // Speed of the spear in m/s
        private const float _damage = 80;

        private bool _hasHit = false;
        private ExplosionAnimation HitAnimation;

        public FireBomb(Vector2 initialCoo, int wY) : base(initialCoo, _damage, _speed, wY, OriginType.EnemyFire)
        {
            Coo = new Vector2(initialCoo.X - 20, initialCoo.Y + 50);
            Image = GraphicManager.LoadImage(Path.Combine(_baseImagePath, "FireBomb" ,"FireBomb.png"), scale: 0.5f);
        }

        public override Rectangle GetHitbox()
        {
            if (State == ParabolicProjectileState.GoingDown)
                return new Rectangle((int)Coo.X, (int)Coo.Y, 59, 30);

            return Rectangle.Empty;
        }

        public override void ApplyHitEffect()
        {
            if (!_hasHit) HitAnimation = new ExplosionAnimation(new Vector2(Coo.X-100, Coo.Y-30));
            _hasHit = true;
        }

        protected override Texture2D GetImage()
        {
            return Image;
        }

        public override void Update()
        {
            if (_hasHit)
            {
                HitAnimation.Update();
                if (HitAnimation.HasEnded)
                {
                    Integrity = 0;
                    BattleField.SetDangerZone(DestinationX, DestinationY, false);
                }

                return;
            }

            base.Update();
            if (State == ParabolicProjectileState.AtDestination)
            {
                Integrity = 0;
                LavaFloorEffect lavaEffect = new LavaFloorEffect(DestinationX, DestinationY);
                BattleField.AddToBattleField(lavaEffect);
            }

            if (Integrity == 0) BattleField.SetDangerZone(DestinationX, DestinationY, false);
        }

        public override void Draw()
        {
            if (_hasHit)
                HitAnimation.Draw();
            else
                base.Draw();      
        }

        public override void Dispose()
        {
            Image?.Dispose();
            HitAnimation?.Dispose();
        }
    }

    internal class FireBombCreationAnimation : Animation
    {
        private class Particle
        {
            public Vector2 Position;
            public Vector2 Velocity;
            public int Size;
            public Color Color;
        }

        #region Properties

        private static readonly List<Color> ParticleColors = new List<Color> { Color.Red, Color.OrangeRed, Color.Yellow };
        private readonly List<Particle> _particles = new();

        private float _spawnTimer;
        private const float _spawnInterval = 0.025f;

        public Vector2 Center { get; set; }

        // Settings
        public const float ParticleSpeed = 150f;
        public const float MinSpawnDistance = 30f;
        public const float MaxSpawnDistance = 120f;
        public const int MinParticleSize = 1;
        public const int MaxParticleSize = 5;

        public const float MaxRadius = 20f;
        public const float RadiusGrowthPerParticle = 0.35f;

        public float Radius { get; private set; } = 1f;

        public new bool HasEnded => Radius >= MaxRadius && _particles.Count == 0;

        #endregion Properties

        public FireBombCreationAnimation(Vector2 center)
        {
            Center = center;
        }

        #region Methods

        private void SpawnParticle()
        {
            float angle = (float)(Utils.Random.RandDouble() * Math.PI * 2);

            float distance = MinSpawnDistance + (float)Utils.Random.RandDouble() * (MaxSpawnDistance - MinSpawnDistance);

            Vector2 offset = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * distance;

            Particle particle = new Particle
            {
                Position = Center + offset,
                Velocity = Vector2.Zero,
                Size = Utils.Random.RandRange(MinParticleSize, MaxParticleSize + 1),
                Color = GetRandomFireColor()
            };

            _particles.Add(particle);
        }

        private Color GetRandomFireColor()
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
            // Spawn particles until the circle reaches its maximum radius.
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