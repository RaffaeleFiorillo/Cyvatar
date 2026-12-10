using Cyvatar.src.Battle.Effects;
using Cyvatar.src.Battle.Weapons;
using Cyvatar.src.GameScenes;
using Cyvatar.src.Utils;
using Cyvatar.src.Utils.Animations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;

namespace Cyvatar.src.Battle.Warriors
{
    public class ShamanGoblin : Goblin
    {
        private const float _imageScale = 2.2f;

        public ShamanGoblin() : base(
            GoblinType.ShamanGoblin,
            7, // Random.RandRanget(5, 8),
            Utils.Random.RandRange(0, 3),
            _imageScale,
            100
        )
        {
            MoveSet = new ShamanGoblinMoveSet(this, _imageScale);
            DeathAnimation = new ShamanGoblinDeathAnimation(Coo, _imageScale);

            MaxHp = 100;
            XMovingProbability = 0.025f;
            YMovingProbability = 0.055f;

            MaxMovingCooldownTime = 1f;
            AttackingProbability = 0.015f;
        }

        public override void UpdateAfterMovement()
        {
            Coo = new Vector2(20 + X * 188, Y * -145 + 780);
            MoveSet?.UpdateCoordinates(Coo);
            DeathAnimation?.UpdateCoordinates(Coo);
            HitValues.RemoveAll(hv => true);

            UpdateHpBarPosition();
            HitBox.X = (int)Coo.X + 20;
            HitBox.Y = (int)Coo.Y + 30;
        }

        public override void UpdateHpBarPosition()
        {
            HpBorderCoo.X = (int)(Coo.X + (IdleImage?.Width ?? 200) + 20);
            HpBorderCoo.Y = (int)Coo.Y + 100;

            HpRectangle.X = (int)HpBorderCoo.X;
            HpRectangle.Y = (int)HpBorderCoo.Y;
            HpRectangle.Y = (int)HpBorderCoo.Y + (HpMaxHeight - HpRectangle.Height);
        }

        public override void AddHp(float value)
        {
            base.AddHp(value);
        }

        protected override void Move()
        {
            RandomCroxMovement();
        }
    }


    public class ShamanGoblinDeathAnimation : SimpleAnimation
    {
        public ShamanGoblinDeathAnimation(Vector2 goblinPosition, float imageScale) : base
            (
                Path.Combine("Battle", "Characters", "Enemies", "ShamanGoblin", "Death"), // Path to the frames
                goblinPosition,  // InitialPosition
                10,               // FramesCount
                6f,              // Frame Speed (F/s)
                0.4f,            // Last Frame Time before animation Ends (s)
                imageScale       // scale for the frame images in the animation
            )
        {
        }

        public override void UpdateCoordinates(Vector2 goblinPosition)
        {
            Coo = goblinPosition;
        }
    }


    public class ShamanGoblinMoveSet : AttackMoveSet
    {
        public ShamanGoblinMoveSet(Enemy moveSetOwner, float imageScale) : base(moveSetOwner)
        {
            MoveSet.Add(new FireBombAttack(moveSetOwner.Coo, imageScale));
        }
    }


    public class FireBombAttack : Attack
    {
        private bool _hasAttacked = false;

        private ShamanGoblinMagicAnimation Animation;

        public FireBombAttack(Vector2 goblinCoo, float imageScale) : base(2)
        {
            Animation = new ShamanGoblinMagicAnimation(goblinCoo, imageScale);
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
            if (Animation.State == ShamanGoblinMagicAnimation.AnimationState.Launching && !_hasAttacked)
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

    public class ShamanGoblinMagicAnimation : Animation
    {
        public enum AnimationState
        {
            Charging,
            Launching
        }

        private Vector2 Coo { get => InvokingAnimation.Coo; }
        public Vector2 FireBombCoo { get => FireBombCreation.Center+new Vector2(0, -30); }
        public AnimationState State = AnimationState.Charging;
        private ShamanGoblinMagicInvokingAnimation InvokingAnimation;
        private FireBombCreationAnimation FireBombCreation;
        private Texture2D LaunchImage;

        private const float TimeInLaunchState = 1;
        private float TimeLeftInLaunchState = TimeInLaunchState;

        public ShamanGoblinMagicAnimation(Vector2 goblinPosition, float imageScale)
        {
            InvokingAnimation = new ShamanGoblinMagicInvokingAnimation(goblinPosition, imageScale);
            LaunchImage = GraphicManager.LoadImage(Path.Combine("Battle", "Characters", "Enemies", "ShamanGoblin", "Launch.png"), scale: imageScale);

            FireBombCreation = new FireBombCreationAnimation(GetFireBombCoordinates());
        }

        public override void Reset()
        {
            InvokingAnimation.Reset();
            HasEnded = false;
            State = AnimationState.Charging;
            FireBombCreation = new FireBombCreationAnimation(GetFireBombCoordinates());

            TimeLeftInLaunchState = TimeInLaunchState;
        }

        public override void UpdateCoordinates(Vector2 goblinPosition)
        {
            InvokingAnimation.UpdateCoordinates(goblinPosition);
            FireBombCreation = new FireBombCreationAnimation(GetFireBombCoordinates());
        }

        private Vector2 GetFireBombCoordinates()
        {
            return new Vector2(Coo.X, Coo.Y +100);
        }

        public override void Update()
        {
            switch (State)
            {
                case AnimationState.Charging:
                    InvokingAnimation.Update();
                    if (InvokingAnimation.HasEnded) InvokingAnimation.Reset();
                    FireBombCreation.Update();

                    if (FireBombCreation.HasEnded) State = AnimationState.Launching;
                    break;

                case AnimationState.Launching:
                    TimeLeftInLaunchState -= GameScene.dt;
                    HasEnded = TimeLeftInLaunchState <= 0;
                    break;
            }
        }

        public override void Draw()
        {
            switch (State)
            {
                case AnimationState.Charging:
                    InvokingAnimation.Draw();
                    FireBombCreation.Draw();
                    break;

                case AnimationState.Launching:
                    GraphicManager.Screen.Draw(LaunchImage, Coo, Color.White);
                    break;
            }
        }

        public override void Dispose()
        {
            InvokingAnimation?.Dispose();
            FireBombCreation?.Dispose();
            LaunchImage?.Dispose();
        }

    }

    public class ShamanGoblinMagicInvokingAnimation : BoomerangAnimation
    {
        public ShamanGoblinMagicInvokingAnimation(Vector2 goblinPosition, float imageScale) : base(
            Path.Combine("Battle", "Characters", "Enemies", "ShamanGoblin", "MagicInvocation"), // Path to the frames
            goblinPosition,  // InitialPosition
            3,               // FramesCount
            6f,              // Frame Speed (F/s)
            0.1f,
            imageScale       // scale for the frame images in the animation
        )
        {
        }

        public override void UpdateCoordinates(Vector2 coo)
        {
            Coo = coo;
        }
    }

    public class FireBomb : ParabolicProjectile
    {
        private static Texture2D Image;
        private const float _speed = 1400;  // Speed of the spear in m/s
        private const float _damage = 80;

        public FireBomb(Vector2 initialCoo, int wY) : base(initialCoo, _damage, _speed, wY, OriginType.EnemyFire)
        {
            Coo = new Vector2(initialCoo.X-20, initialCoo.Y + 50);
            Image = GraphicManager.LoadImage(Path.Combine(_baseImagePath, "FireBomb.png"), scale: 0.5f);
        }

        public override Rectangle GetHitbox()
        {
            if (State == ParabolicProjectileState.AtDestination)
                return new Rectangle((int)Coo.X, (int)Coo.Y, 59, 30);

            return Rectangle.Empty;

        }

        protected override Texture2D GetImage()
        {
            return Image;
        }

        public override void Update()
        {
            base.Update();
            if (State == ParabolicProjectileState.AtDestination)
            {
                Integrity = 0;
                LavaFloorEffect lavaEffect = new LavaFloorEffect(DestinationX, DestinationY);
                BattleField.AddToBattleField(lavaEffect);
            }
        }

        public override void Dispose()
        {
            Image?.Dispose();
        }
    }

    public class FireBombCreationAnimation : Animation
    {
        private class Particle
        {
            public Vector2 Position;
            public Vector2 Velocity;
            public int Size;
            public Color Color;
        }

        #region Properties

        private static readonly List<Color> ParticleColors = new List<Color>{Color.Red, Color.OrangeRed, Color.Yellow};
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