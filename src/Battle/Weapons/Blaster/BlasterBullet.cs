using Cyvatar.src.Battle.Interactables;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Cyvatar.src.Battle.Warriors;


namespace Cyvatar.src.Battle.Weapons.Blaster
{
    public abstract class BlasterBullet : Interactable
    {
        public float CurrentFrame { get; set; } = 0;
        protected static readonly List<Texture2D> Frames;
        protected Damage _Damage;

        protected BlasterBullet(Damage damage, int pY) : base(OriginType.FriendlyFire, pY)
        {
            _Damage = damage;
        }

        protected Vector2 GetBulletCoo(Vector2 playerCoo, int blasterLevel)
        {
            return new Vector2(playerCoo.X + 180 + 30 * blasterLevel, playerCoo.Y + 85);
        }

        public override void ApplyHitEffect(Warrior warrior)
        {
            warrior.TakeDamage(_Damage);
            Destroy();
        }

        public override Rectangle GetHitbox()
        {
            return new Rectangle((int)Coo.X + 8, (int)Coo.Y + 10, 50, 50);
        }

        protected override void ONStateDraw()
        {
            // GraphicManager.DrawRectangle(GetHitbox(), Color.Red);
        }

        public override void Dispose()
        {
            foreach (var frame in Frames) frame.Dispose();
            Frames.Clear();
        }
    }
}
