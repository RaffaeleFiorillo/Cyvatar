using Cyvatar.src.GameScenes;
using Cyvatar.src.Utils.Movement;
using Microsoft.Xna.Framework;


namespace Cyvatar.src.Battle.Interactables.Damagers
{
    public abstract class LinearProjectile : Damager
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="wY">Warrior Y coordinate on the BattleField Cell Grid.</param>
        public LinearProjectile(Vector2 initialCoo, int wY, float damage, float speed, OriginType origin) : base(origin, damage, 4-wY)
        {
            Vector2 coo = new Vector2(initialCoo.X, initialCoo.Y + 50);
            Movement = new LinearMovementManager(coo, speed);
        }

        public override void Draw()
        {
            GraphicManager.Screen.Draw(GetImage(), Coo, Color.White);
        }
    }
}
