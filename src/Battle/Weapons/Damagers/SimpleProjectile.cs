using Cyvatar.src.GameScenes;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace Cyvatar.src.Battle.Weapons
{
    public abstract class SimpleProjectile : Damager
    {
        protected readonly float Speed;  // Speed of the projectile in m/s

        public SimpleProjectile(Vector2 initialCoo, float damage, float speed, OriginType origin) : base(origin, damage)
        {
            Coo = new Vector2(initialCoo.X, initialCoo.Y + 50);
            Speed = speed;
        }

        public override void Update()
        {
            Coo.X -= Speed * GameScene.dt;
        }

        public override void Draw()
        {
            GraphicManager.Screen.Draw(GetImage(), Coo, Color.White);
        }
    }
}
