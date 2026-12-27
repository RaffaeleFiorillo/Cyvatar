using Cyvatar.src.Battle.Attacks;
using Cyvatar.src.Battle.Fields;
using Cyvatar.src.GameScenes;
using Cyvatar.src.Utils;
using Microsoft.Xna.Framework;


namespace Cyvatar.src.Battle.Warriors.Enemies.Goblins.Archer
{
    public class MultiArrowAttack : FrameAttack
    {
        private bool HasAttacked = false;

        /// <summary>
        /// The number of arrows to shoot has been decided.
        /// </summary>
        private bool HasChosenAttackNumber = false;
        private float FinalPoseTime = 0; // Amount of time (seconds) spent on the final pose;

        /// <summary>
        /// Number of arrows that are shot one after the other.
        /// </summary>
        private int attackNumber = 0;

        public MultiArrowAttack(Vector2 goblinCoo, float imageScale) : base(
            new ShootAnimation(goblinCoo, imageScale, framespeed: 12, lastFrameTime: 0),
            3f  // Cooldown time in seconds
        )
        { }

        public override void Reset()
        {
            base.Reset();
            HasChosenAttackNumber = false;
            HasAttacked = false;
            FinalPoseTime = 1;  // every final pose after a multi-shot lasts 1 second;
        }

        public override void Update(Enemy enemy)
        {
            if (!HasChosenAttackNumber)
            {
                attackNumber = Random.RandRange(1, 3);
                HasChosenAttackNumber = true;
            }

            if (AttackAnimation.HasEnded)
            {
                // if all arrows have been shot, the Attack reaches an end
                if (attackNumber == 0)
                {
                    HasEnded = FinalPoseTime <= 0; // Inform that the Attack has ended
                    FinalPoseTime -= GameScene.dt;
                    return;
                }

                AttackAnimation.Reset();
                attackNumber -= 1;
                HasAttacked = false;
            }

            // On the last frame, if the arrow hasn't been thrown yet, it throws it
            if (AttackAnimation.CurrentFrame == AttackAnimation.FrameCount - 1 && !HasAttacked)
            {
                // Adds the Spear to the list of damagers in the Battle Field
                BattleField.Interactables.Add(new GoblinArrow(enemy.Coo, enemy.Y));
                HasAttacked = true;  // inform that the arrow has been shot
            }

            base.Update(enemy);
        }
    }
}
