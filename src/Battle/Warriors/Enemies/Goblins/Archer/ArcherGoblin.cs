using Cyvatar.src.Battle.Attacks;
using Cyvatar.src.Battle.Warriors.Enemies;
using Cyvatar.src.Battle.Warriors.Enemies.Goblins.Archer;
using Cyvatar.src.Utils;
using Cyvatar.src.Utils.Animations;
using Cyvatar.src.Utils.Movement;
using Microsoft.Xna.Framework;
using System.IO;


namespace Cyvatar.src.Battle.Warriors
{
    public class ArcherGoblin : Goblin
    {
        private const float _imageScale = 2.2f;
        private const float _maxHp = 100;

        public ArcherGoblin() : base(
            GoblinType.ArcherGoblin,
            Random.RandRange(5, 8),
            Random.RandRange(0, 3),
            _imageScale,
            _maxHp
        )
        {
            MoveSet = new ArcherGoblinMoveSet(this, _imageScale);
            DeathAnimation = new ArrowGoblinDeathAnimation(Coo, _imageScale);

            var movement = new RandomMovement(this, Coo);
            movement.XMovingProbability = 0.025f;
            movement.YMovingProbability = 0.055f;
            movement.MaxMovingCooldownTime = 1f;
            Movement = movement;

            AttackingProbability = 0.015f;
            HitBox.Width = 70;

            _HpBar = new HpBar(Coo, new Vector2(170, 35), _maxHp);
        }

        public override void UpdateAfterMovement()
        {
            Coo = new Vector2(X*188 - 20, Y*-145 + 840);
            base.UpdateAfterMovement();

            HitBox.X = (int)Coo.X + 80;
            HitBox.Y = (int)Coo.Y + 30;
        }

        public override void AddHp(float value)
        {
            base.AddHp(value);
        }
    }


    public class ArrowGoblinDeathAnimation : SimpleAnimation
    {
        public ArrowGoblinDeathAnimation(Vector2 goblinPosition, float imageScale) : base
            (
                Path.Combine("Battle", "Characters", "Enemies", "ArcherGoblin", "Death"), // Path to the frames
                goblinPosition,  // InitialPosition
                10,               // FramesCount
                12f,              // Frame Speed (F/s)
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

    public class ArcherGoblinMoveSet : AttackMoveSet
    {
        public ArcherGoblinMoveSet(Enemy moveSetOwner, float imageScale) : base(moveSetOwner)
        {
            MoveSet.Add(new ArrowAttack(moveSetOwner.Coo, imageScale));
            MoveSet.Add(new MultiArrowAttack(moveSetOwner.Coo, imageScale));
        }
    }
}
