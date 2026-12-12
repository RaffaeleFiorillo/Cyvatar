using Cyvatar.src.GameScenes;
using Microsoft.Xna.Framework;


namespace Cyvatar.src.Battle.Weapons
{
    public abstract class SimpleProjectile : Damager
    {
        protected float Speed;  // Speed of the projectile in m/s

        /// <summary>
        /// 
        /// </summary>
        /// <param name="wY">Warrior Y coordinate on the BattleField Cell Grid.</param>
        public SimpleProjectile(Vector2 initialCoo, int wY, float damage, float speed, OriginType origin) : base(origin, damage, 4-wY)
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
