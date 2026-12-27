using Cyvatar.src.Battle.Attacks;
using Cyvatar.src.Utils.Animations;
using Microsoft.Xna.Framework;
using System.IO;
using Cyvatar.src.Battle.Interactables;
using Cyvatar.src.Battle.Fields;


namespace Cyvatar.src.Battle.Warriors.Enemies.Goblins.Spear
{
    public class SpearThrustAttack : FrameAttack
    {
        private Interactable _spearHead;
        private bool _hasAttacked = false;
        private bool _enemyCooHasBeenReset = false;

        public SpearThrustAttack(Vector2 goblinCoo, float imageScale) :
            base(
                new SpearThrustAnimation(goblinCoo, imageScale),
                2  // Cooldown time in seconds
            )
        { }

        public override void Reset()
        {
            base.Reset();
            _spearHead = null;
            _hasAttacked = false;
            _enemyCooHasBeenReset = false;
        }

        public override void Update(Enemy enemy)
        {
            base.Update(enemy);
            HasEnded = AttackAnimation.HasEnded;

            // Damage is dealt when the goblin is fully extended forward.
            if (((BoomerangAnimation)AttackAnimation).AtMiddlePoint)
            {
                if (!_hasAttacked)
                {
                    enemy.Coo = new Vector2(enemy.Coo.X - 20, enemy.Coo.Y);  // Make the Goblin go a little further when thrusting.
                    AttackAnimation.UpdateCoordinates(enemy.Coo);
                    _spearHead = new GoblinThrustSpear(enemy.Coo, enemy.Y);
                    BattleField.Interactables.Add(_spearHead);
                    _hasAttacked = true;
                }
                return;
            }

            if (_hasAttacked && !_enemyCooHasBeenReset)
            {
                enemy.Coo = new Vector2(enemy.Coo.X + 20, enemy.Coo.Y);  // Make the Goblin go back to normal position
                AttackAnimation.UpdateCoordinates(enemy.Coo);
                _enemyCooHasBeenReset = true;
            }

            // When the Goblin retracts the spear to go back to the idle position, the Damager is destroyed to simulate the end of the attack.
            _spearHead?.Destroy();
        }
    }


    public class SpearThrustAnimation : BoomerangAnimation
    {
        public SpearThrustAnimation(Vector2 goblinPosition, float imageScale) : base
            (
                Path.Combine("Battle", "Characters", "Enemies", "SpearGoblin", "Thrust"), // Path to the frames
                goblinPosition,  // InitialPosition
                3,               // FramesCount
                6f,              // Frame Speed (F/s)
                0.5f,            // Last Frame Time before animation starts going backwards.
                imageScale       // scale for the frame images in the animation
            )
        {

        }

        public override void UpdateCoordinates(Vector2 goblinPosition)
        {
            Coo = new Vector2(goblinPosition.X - 60, goblinPosition.Y); ;
        }
    }

    public class GoblinThrustSpear : Interactable
    {
        private static Damage _Damage = new Damage(50);
        protected Rectangle _hitBox;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="wY">Warrior's Cell Y coordinate on the BattleField Grid.</param>
        public GoblinThrustSpear(Vector2 referenceCoo, int wY) : base(OriginType.EnemyFire, wY) 
        {
            GenerateHitbox(referenceCoo);
        }

        protected void GenerateHitbox(Vector2 referenceCoo)
        {
            _hitBox = new Rectangle((int)referenceCoo.X - 60, (int)referenceCoo.Y + 70, 30, 30);
        }

        public override void ApplyHitEffect(Warrior warrior)
        {
            warrior.TakeDamage(_Damage);
            Destroy();
        }

        public override Rectangle GetHitbox()
        {
            return _hitBox;
        }

        protected override void ONStateDraw()
        {
            // Does nothing by design
        }

        protected override void ONStateUpdate()
        {
            // Does nothing by design
        }
    }
}