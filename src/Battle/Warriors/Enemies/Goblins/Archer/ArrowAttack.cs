using Cyvatar.src.Battle.Attacks;
using Cyvatar.src.Battle.Fields;
using Microsoft.Xna.Framework;


namespace Cyvatar.src.Battle.Warriors.Enemies.Goblins.Archer
{
    public class ArrowAttack : FrameAttack
    {
        private bool HasAttacked = false;

        public ArrowAttack(Vector2 goblinCoo, float imageScale) : base(
            new ShootAnimation(goblinCoo, imageScale),
            0.5f  // Cooldown time in seconds
        )
        { }

        public override void Reset()
        {
            base.Reset();
            HasAttacked = false;
        }

        public override void Update(Enemy enemy)
        {
            HasEnded = AttackAnimation.HasEnded;

            // On the last frame, if the spear hasn't been thrown yet, it throws it
            if (AttackAnimation.CurrentFrame == AttackAnimation.FrameCount - 1 && !HasAttacked)
            {
                // Adds the Spear to the list of damagers in the Battle Field
                BattleField.Interactables.Add(new GoblinArrow(enemy.Coo, enemy.Y));
                HasAttacked = true;  // inform that the spear has been thrown
            }

            base.Update(enemy);
        }
    }
}