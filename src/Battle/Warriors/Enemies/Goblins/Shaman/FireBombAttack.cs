using Cyvatar.src.Battle.Animations;
using Cyvatar.src.Battle.Attacks;
using Cyvatar.src.Battle.Effects;
using Cyvatar.src.Battle.Interactables.Damagers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.IO;
using Cyvatar.src.Battle.Interactables;


namespace Cyvatar.src.Battle.Warriors.Enemies.Goblins.Shaman
{
    public class FireBombAttack : SpellAttack
    {
        public FireBombAttack(Vector2 goblinCoo, float imageScale) : base(new FireBombSpellAnimation(goblinCoo, imageScale))
        {}

        protected override Interactable CreateMagicInteractable(Enemy enemy) 
        { 
            return new FireBomb(_Animation.SpellCoo, enemy.Y);
        }
    }


    internal class FireBombSpellAnimation : SpellAnimation
    {
        public FireBombSpellAnimation(Vector2 goblinPosition, float imageScale)
        {
            WarriorCastingAnimation = new SpellCastingAnimation(goblinPosition, imageScale);
            LaunchImage = GraphicManager.LoadImage(Path.Combine("Battle", "Characters", "Enemies", "ShamanGoblin", "Launch.png"), scale: imageScale);

            SummonAnimation = new FireBombCreationAnimation(GetFireBombCoordinates());
        }

        #region Methods

        public override void Reset()
        {
            base.Reset();
            SummonAnimation.Reset();
        }

        public override void UpdateCoordinates(Vector2 warriorPosition)
        {
            base.UpdateCoordinates(warriorPosition);
            SummonAnimation.Center = GetFireBombCoordinates();
        }

        private Vector2 GetFireBombCoordinates()
        {
            return new Vector2(Coo.X, Coo.Y + 100);
        }

        #endregion Methods
    }

    internal class FireBomb : ParabolicDamager
    {
        private static Texture2D Image;
        private const float _speed = 1400;
        private const float _damage = 80;

        private bool _hasHit = false;
        private ExplosionAnimation HitAnimation;

        public FireBomb(Vector2 initialCoo, int wY) : base(initialCoo, _damage, _speed, wY, OriginType.EnemyFire)
        {
            Movement.Coo = new Vector2(initialCoo.X - 20, initialCoo.Y + 50);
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

    internal class FireBombCreationAnimation : MagicSummonAnimation
    {
        public FireBombCreationAnimation(Vector2 center) : 
            base(
                center,
                new List<Color> { Color.Red, Color.OrangeRed, Color.Yellow }
            )
        {
            Center = center;
        }
    }
}