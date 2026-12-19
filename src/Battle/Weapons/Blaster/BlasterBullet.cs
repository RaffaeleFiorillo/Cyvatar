using Cyvatar.src.Battle.Interactables;
using Cyvatar.src.Battle.Interactables.Damagers;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Microsoft.Xna.Framework;


namespace Cyvatar.src.Battle.Weapons.Blaster
{
    public abstract class BlasterBullet : Damager
    {
        public float CurrentFrame { get; set; } = 0;
        protected static readonly List<Texture2D> Frames;

        protected BlasterBullet(float damage, int pY) : base(OriginType.FriendlyFire, damage, pY)
        {
        }

        protected Vector2 GetBulletCoo(Vector2 playerCoo, int blasterLevel)
        {
            return new Vector2(playerCoo.X + 180 + 30 * blasterLevel, playerCoo.Y + 85);
        }

        public override Rectangle GetHitbox()
        {
            // Example: adjust these values to match the sprite size
            return new Rectangle((int)Coo.X + 8, (int)Coo.Y + 10, 50, 50);
        }

        // Draw bullet using MonoGame's SpriteBatch
        public override void Draw()
        {
            GraphicManager.DrawRectangle(GetHitbox(), Color.Red);
            GraphicManager.Draw(GetImage(), Coo, Color.White);
        }

        public override void Dispose()
        {
            foreach (var frame in Frames) frame.Dispose();
            Frames.Clear();
        }
    }
}
