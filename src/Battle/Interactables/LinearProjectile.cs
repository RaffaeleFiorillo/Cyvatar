using Cyvatar.src.GameScenes;
using Cyvatar.src.Utils.Movement;
using Microsoft.Xna.Framework;


namespace Cyvatar.src.Battle.Interactables
{
    public abstract class LinearProjectile : Interactable
    {
        /// <summary>
        /// </summary>
        /// <param name="wY">Warrior Y coordinate on the BattleField Cell Grid.</param>
        public LinearProjectile(Vector2 initialCoo, int wY, float speed, OriginType origin) : base(origin, wY)
        {
            Vector2 coo = new Vector2(initialCoo.X, initialCoo.Y + 50);
            Movement = new LinearMovement(coo, speed);
        }

        protected override void ONStateUpdate()
        {
            Movement.Update();
        }

        protected override void ONStateDraw()
        {
            // GraphicManager.DrawRectangle(GetHitbox(), Color.Red);
        }
    }
}