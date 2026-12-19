using Cyvatar.src.Battle.Attacks;
using Cyvatar.src.Battle.Warriors.Enemies.Goblins.Spear;
using Cyvatar.src.Utils;
using Cyvatar.src.Utils.Animations;
using Cyvatar.src.Utils.Movement;
using Microsoft.Xna.Framework;
using System.IO;


namespace Cyvatar.src.Battle.Warriors
{
    public class SpearGoblin : Goblin
    {
        private const float _imageScale = 2.2f;

        public SpearGoblin() : base(
            GoblinType.SpearGoblin,
            5, // Random.RandRanget(5, 8),
            Random.RandRange(0, 3),
            _imageScale, 
            100
        )
        {
            MoveSet = new SpearGoblinMoveSet(this, _imageScale);
            DeathAnimation = new SpearGoblinDeathAnimation(Coo, _imageScale);

            MaxHp = 100;

            var movement = new RandomMovement(this, Coo);
            movement.XMovingProbability = 0.025f;
            movement.YMovingProbability = 0.055f;
            movement.MaxMovingCooldownTime = 1f;
            Movement = movement;

            AttackingProbability = 0.005f;
        }

        public override void UpdateAfterMovement()
        {
            Coo = new Vector2(20 + X*188, Y*-145 + 820);
            base.UpdateAfterMovement();

            HitBox.X = (int)Coo.X + 20;
            HitBox.Y = (int)Coo.Y + 30;
        }

        public override void UpdateHpBarPosition()
        {
            HpBorderCoo.X = (int)(Coo.X + (IdleImage?.Width ?? 200) + 20);
            HpBorderCoo.Y = (int)Coo.Y + 70;

            HpRectangle.X = (int)HpBorderCoo.X;
            HpRectangle.Y = (int)HpBorderCoo.Y;
            HpRectangle.Y = (int)HpBorderCoo.Y + (HpMaxHeight - HpRectangle.Height);
        }

        public override void AddHp(float value)
        {
            base.AddHp(value);
        }
    }


    public class SpearGoblinDeathAnimation: SimpleAnimation
    {
        public SpearGoblinDeathAnimation(Vector2 goblinPosition, float imageScale) : base
            (
                Path.Combine("Battle", "Characters", "Enemies", "SpearGoblin", "Death"), // Path to the frames
                goblinPosition,  // InitialPosition
                8,               // FramesCount
                6f,              // Frame Speed (F/s)
                0.4f,            // Last Frame Time before animation Ends (s)
                imageScale       // scale for the frame images in the animation
            )
        {
        }

        public override void UpdateCoordinates(Vector2 goblinPosition)
        {
            Coo = goblinPosition;
        }
    }

    public class SpearGoblinMoveSet : AttackMoveSet
    {
        public SpearGoblinMoveSet(Enemy moveSetOwner, float imageScale):base(moveSetOwner)
        {
            MoveSet.Add(new SpearThrowAttack(moveSetOwner.Coo, imageScale));
            MoveSet.Add(new SpearThrustAttack(moveSetOwner.Coo, imageScale));
        }
    }
}