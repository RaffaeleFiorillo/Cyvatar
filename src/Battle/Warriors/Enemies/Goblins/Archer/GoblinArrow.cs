using Microsoft.Xna.Framework.Graphics;
using System.IO;
using Microsoft.Xna.Framework;
using Cyvatar.src.Battle.Interactables;

namespace Cyvatar.src.Battle.Warriors.Enemies.Goblins.Archer
{
    public class GoblinArrow : LinearProjectile
    {
        private static Texture2D Image;
        protected const float _speed = -900;  // Speed of the spear in m/s
        private static Damage _Damage = new Damage(5);

        public GoblinArrow(Vector2 initialCoo, int wY) : base(initialCoo, wY, _speed, OriginType.EnemyFire)
        {
            Image = GraphicManager.LoadImage(Path.Combine("Battle", "Weapons", "GoblinArrow.png"), scale: 2.2f);
        }

        public override Rectangle GetHitbox()
        {
            return new Rectangle((int)Coo.X, (int)Coo.Y, 100, 30);
        }

        public override void ApplyHitEffect(Warrior warrior)
        {
            warrior.TakeDamage(_Damage);
            Destroy();
        }

        protected override void ONStateDraw()
        {
            GraphicManager.Draw(Image, Coo);
        }

        public override void Dispose()
        {
            base.Dispose();
            Image?.Dispose();
        }
    }
}
