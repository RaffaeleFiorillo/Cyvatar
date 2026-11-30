using Cyvatar.src.Battle.Weapons;
using Cyvatar.src.Utils;
using Cyvatar.src.Utils.Animations;
using Microsoft.Xna.Framework;
using System.IO;

namespace Cyvatar.src.Battle.Warriors
{
    public class ShamanGoblin : Goblin
    {
        private const float _imageScale = 2.2f;

        public ShamanGoblin() : base(
            GoblinType.ShamanGoblin,
            7, // Random.RandRanget(5, 8),
            Random.RandRange(0, 3),
            _imageScale,
            100
        )
        {
            MoveSet = new ShamanGoblinMoveSet(this, _imageScale);
            DeathAnimation = new ShamanGoblinDeathAnimation(Coo, _imageScale);
            UpdateAfterMovement();
            HitBox = new Rectangle((int)Coo.X + 20, (int)Coo.Y + 30, 100, 120);

            MaxHp = 100;
            XMovingProbability = 0.025f;
            YMovingProbability = 0.055f;

            MaxMovingCooldownTime = 1f;
            AttackingProbability = 0.015f;
        }

        public override void UpdateAfterMovement()
        {
            Coo = new Vector2(20 + X * 188, Y * -145 + 820);
            MoveSet?.UpdateCoordinates(Coo);
            DeathAnimation?.UpdateCoordinates(Coo);
            HitValues.RemoveAll(hv => true);

            HitBox.X = (int)Coo.X + 20;
            HpRectangle.X = (int)Coo.X + 2;
            HitBox.Y = (int)Coo.Y + 30;
            HpRectangle.Y = (int)Coo.Y + 5;
        }

        public override void AddHp(float value)
        {
            base.AddHp(value);
        }

        protected override void Move()
        {
            RandomCroxMovement();
        }
    }

    public class ShamanGoblinDeathAnimation : SimpleAnimation
    {
        public ShamanGoblinDeathAnimation(Vector2 goblinPosition, float imageScale) : base
            (
                Path.Combine("Battle", "Characters", "Enemies", "ShamanGoblin", "Death"), // Path to the frames
                goblinPosition,  // InitialPosition
                10,               // FramesCount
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

    public class ShamanGoblinMoveSet : AttackMoveSet
    {
        public ShamanGoblinMoveSet(Enemy moveSetOwner, float imageScale) : base(moveSetOwner)
        {
        }
    }
}
