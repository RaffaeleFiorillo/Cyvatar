using Cyvatar.src.Battle.Warriors;
using Microsoft.Xna.Framework;


namespace Cyvatar.src.Utils.Movement
{
    public abstract class NPCMovement : MovementManager
    {
        public Timer Cooldown = new Timer(1);
        protected Enemy Owner;

        public NPCMovement(Enemy owner, Vector2 coo) : base(coo, new Vector2())
        {
            Owner = owner;
        }
    }
}
