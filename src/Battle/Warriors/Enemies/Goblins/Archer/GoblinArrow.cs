using Cyvatar.src.Battle.Weapons;
using Microsoft.Xna.Framework.Graphics;
using System.IO;
using Microsoft.Xna.Framework;


namespace Cyvatar.src.Battle.Warriors.Enemies.Goblins.Archer
{
    public class GoblinArrow : SimpleProjectile
    {
        private static Texture2D Image;
        protected const float _speed = 900;  // Speed of the spear in m/s
        private const float _damage = 5;

        public GoblinArrow(Vector2 initialCoo, int wY) : base(initialCoo, wY, _damage, _speed, OriginType.EnemyFire)
        {
            Coo = new Vector2(initialCoo.X, initialCoo.Y + 50);
            Image = GraphicManager.LoadImage(Path.Combine(_baseImagePath, "GoblinArrow.png"), scale: 2.2f);
        }

        protected override Texture2D GetImage() { return Image; }

        public override Rectangle GetHitbox()
        {
            return new Rectangle((int)Coo.X, (int)Coo.Y, 100, 30);
        }

        public override void Dispose()
        {
            Image?.Dispose();
        }
    }
}
