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

            MaxHp = 100;
            XMovingProbability = 0.025f;
            YMovingProbability = 0.055f;

            MaxMovingCooldownTime = 1f;
            AttackingProbability = 0.015f;
        }

        public override void UpdateAfterMovement()
        {
            Coo = new Vector2(20 + X * 188, Y * -145 + 780);
            MoveSet?.UpdateCoordinates(Coo);
            DeathAnimation?.UpdateCoordinates(Coo);
            HitValues.RemoveAll(hv => true);

            UpdateHpBarPosition();
            HitBox.X = (int)Coo.X + 20;
            HitBox.Y = (int)Coo.Y + 30;
        }

        public override void UpdateHpBarPosition()
        {
            HpBorderCoo.X = (int)(Coo.X + (IdleImage?.Width ?? 200) + 20);
            HpBorderCoo.Y = (int)Coo.Y + 100;

            HpRectangle.X = (int)HpBorderCoo.X;
            HpRectangle.Y = (int)HpBorderCoo.Y;
            HpRectangle.Y = (int)HpBorderCoo.Y + (HpMaxHeight - HpRectangle.Height);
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

    public class ShamanGoblinMagicAnimation : SimpleAnimation
    {
        public ShamanGoblinMagicAnimation(Vector2 goblinPosition, float imageScale) : base
        (
            Path.Combine("Battle", "Characters", "Enemies", "ShamanGoblin", "Magic"), // Path to the frames
            goblinPosition,  // InitialPosition
            4,               // FramesCount
            6f,              // Frame Speed (F/s)
            0.8f,            // Last Frame Time before animation Ends (s)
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
            MoveSet.Add(new FireBombAttack(moveSetOwner.Coo, imageScale));
        }
    }

    public class FireBombAttack : Attack
    {
        private bool _hasAttacked = false;

        public FireBombAttack(Vector2 goblinCoo, float imageScale) : base(
            new ShamanGoblinMagicAnimation(goblinCoo, imageScale),
            2  // Cooldown time in seconds
        )
        { }

        public override void Reset()
        {
            base.Reset();
            _hasAttacked = false;
        }

        public override void Update(Enemy enemy)
        {
            HasEnded = AttackAnimation.HasEnded;

            // On the last frame, if the spear hasn't been thrown yet, it throws it
            if (AttackAnimation.CurrentFrame == AttackAnimation.FrameCount - 1 && !_hasAttacked)
            {
                // Adds the Spear to the list of damagers in the Battle Field
                BattleField.Damagers.Add(new GoblinThrowSpear(enemy.Coo));
                _hasAttacked = true;  // inform that the spear has been thrown
            }
        }
    }
}
