using Cyvatar.src.Battle.Animations;
using Cyvatar.src.Battle.Attacks;
using Cyvatar.src.Battle.Effects;
using Cyvatar.src.Battle.Interactables.Damagers;
using Cyvatar.src.Battle.Interactables;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.IO;


namespace Cyvatar.src.Battle.Warriors.Enemies.Goblins.Shaman
{
    public class MagicShieldAttack : SpellAttack
    {
        public MagicShieldAttack(Vector2 goblinCoo, float imageScale) : base(new MagicShieldSpellAnimation(goblinCoo, imageScale))
        { }

        protected override Damager CreateMagicDamager(Enemy enemy)
        {
            return new FireBomb(_Animation.SpellCoo, enemy.Y);
        }
    }


    internal class MagicShieldSpellAnimation : SpellAnimation
    {
        public MagicShieldSpellAnimation(Vector2 goblinPosition, float imageScale)
        {
            WarriorCastingAnimation = new SpellCastingAnimation(goblinPosition, imageScale);
            LaunchImage = GraphicManager.LoadImage(Path.Combine("Battle", "Characters", "Enemies", "ShamanGoblin", "Launch.png"), scale: imageScale);

            SummonAnimation = new MagicShieldCreationAnimation(GetMagicShieldCoordinates());
        }

        #region Methods

        public override void Reset()
        {
            base.Reset();
            SummonAnimation = new MagicShieldCreationAnimation(GetMagicShieldCoordinates());
        }

        public override void UpdateCoordinates(Vector2 warriorPosition)
        {
            base.UpdateCoordinates(warriorPosition);
            SummonAnimation.Center = GetMagicShieldCoordinates();
        }

        private Vector2 GetMagicShieldCoordinates()
        {
            return new Vector2(Coo.X, Coo.Y + 100);
        }

        #endregion Methods
    }
    
    internal class MagicShield : OrbitingDamager
    {
        private static Texture2D Image;
        private const float _speed = 1400;
        private bool _hasHit = false;
        // private ShieldExpansionAnimation HitAnimation;
        private MagicShieldCreationAnimation CreationAnimation;

        public MagicShield(Vector2 goblinCoo, int wY) : base(goblinCoo, 0, _speed, wY, OriginType.EnemyFire, rotations:3)
        { }

        protected override Texture2D GetImage()
        {
            return Image;
        }

        public override Rectangle GetHitbox()
        {
            return new Rectangle() ;
        }

        public override void Dispose()
        {
            Image?.Dispose();
            CreationAnimation?.Dispose();
            // HitAnimation?.Dispose();
        }
    }
    
    internal class MagicShieldCreationAnimation : MagicSummonAnimation
    {
        public MagicShieldCreationAnimation(Vector2 center) :
            base(
                center,
                new List<Color> { Color.Blue, Color.AliceBlue, Color.White}
            )
        {
            Center = center;
        }
    }
}
