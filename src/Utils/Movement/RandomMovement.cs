using Cyvatar.src.Battle;
using Cyvatar.src.Battle.Warriors;
using Microsoft.Xna.Framework;


namespace Cyvatar.src.Utils.Movement
{
    public class RandomMovement : NPCMovement
    {
        public float XMovingProbability = 0.025f;
        public float YMovingProbability = 0.035f;

        public RandomMovement(Enemy owner, Vector2 coo) : base(owner, coo){}

        public override void Update()
        {
            if (MovingCooldownTime > 0)
                return;

            if (Random.RandDouble() < YMovingProbability)
            {
                int newY = Random.RandDouble() > 0.5f ? Owner.Y - 1 : Owner.Y + 1;
                if (newY != Owner.Y && BattleField.IsAllowedOnCell(Owner, Owner.X, newY))
                {
                    Owner.Y = newY;
                    MovingCooldownTime = MaxMovingCooldownTime;
                    return;
                }
            }

            if (Random.RandDouble() < XMovingProbability)
            {
                int newX = Random.RandDouble() > 0.5f ? Owner.X - 1 : Owner.X + 1;
                if (newX != Owner.X && BattleField.IsAllowedOnCell(Owner, newX, Owner.Y))
                {
                    Owner.X = newX;
                    MovingCooldownTime = MaxMovingCooldownTime;
                }
            }
        }
    }
}
