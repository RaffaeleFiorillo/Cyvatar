using Cyvatar.src.Battle.Attacks;
using Cyvatar.src.Battle.Warriors.Enemies;
using Cyvatar.src.Battle.Warriors.Enemies.Goblins.Shaman;
using Cyvatar.src.Utils.Animations;
using Cyvatar.src.Utils.Movement;
using Microsoft.Xna.Framework;
using System.IO;


namespace Cyvatar.src.Battle.Warriors
{
    public class ShamanGoblin : Goblin
    {
        private const float _imageScale = 2.2f;
        private const float _maxHp = 100;

        public ShamanGoblin() : base(
            GoblinType.ShamanGoblin,
            7, // Random.RandRanget(5, 8),
            Utils.Random.RandRange(0, 3),
            _imageScale,
            _maxHp
        )
        {
            MoveSet = new ShamanGoblinMoveSet(this, _imageScale);
            DeathAnimation = new ShamanGoblinDeathAnimation(Coo, _imageScale);

            var movement = new RandomMovement(this, Coo);
            movement.XMovingProbability = 0.025f;
            movement.YMovingProbability = 0.055f;
            Movement = movement;

            AttackingProbability = 0.015f;

            _HpBar = new HpBar(Coo, new Vector2(150, 100), _maxHp);
        }

        public override void UpdateAfterMovement()
        {
            Coo = new Vector2(20 + X*188, Y*-145 + 780);
            base.UpdateAfterMovement();

            HitBox.X = (int)Coo.X + 40;
            HitBox.Y = (int)Coo.Y + 90;
        }

        public override void AddHp(float value)
        {
            base.AddHp(value);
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
            MoveSet.Add(new FireBombAttack(moveSetOwner.Coo, imageScale));
            MoveSet.Add(new HealingSpellAttack(moveSetOwner.Coo, imageScale));
            // MoveSet.Add(new MagicShieldAttack(moveSetOwner.Coo, imageScale));
        }
    }
}