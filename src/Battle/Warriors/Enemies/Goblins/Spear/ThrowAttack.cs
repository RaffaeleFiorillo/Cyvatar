using Cyvatar.src.Battle.Attacks;
using Cyvatar.src.Utils.Animations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.IO;
using Cyvatar.src.Battle.Interactables;
using Cyvatar.src.Battle.Fields;


namespace Cyvatar.src.Battle.Warriors.Enemies.Goblins.Spear
{
    public class SpearThrowAttack : FrameAttack
    {
        private bool _hasAttacked = false;

        public SpearThrowAttack(Vector2 goblinCoo, float imageScale) : base(
            new SpearThrowAnimation(goblinCoo, imageScale),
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
                BattleField.Interactables.Add(new Spear(enemy.Coo, enemy.Y));
                _hasAttacked = true;  // inform that the spear has been thrown
            }

            base.Update(enemy);
        }
    }


    public class Spear : LinearProjectile
    {
        private static Texture2D Image;
        protected const float _speed = -600;  // Speed of the spear in m/s
        private static Damage _Damage = new Damage(30);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="wY">Warrior Y coordinate on the BattleField Cell Grid.</param>
        public Spear(Vector2 initialCoo, int wY) : base(initialCoo, wY, _speed, OriginType.EnemyFire)
        {
            Image = GraphicManager.LoadImage(Path.Combine("Battle", "Weapons", "GoblinSpear.png"), scale: 2.2f);
        }

        public override Rectangle GetHitbox()
        {
            // Example: adjust these values to match the sprite size
            return new Rectangle((int)Coo.X, (int)Coo.Y, 100, 30);
        }

        public override void ApplyHitEffect(Warrior warrior)
        {
            warrior.TakeDamage(_Damage);
            Destroy();
        }

        protected override void ONStateDraw()
        {
            GraphicManager.Draw(Image, Coo);
        }

        public override void Dispose()
        {
            base.Dispose();
            Image?.Dispose();
        }
    }

    public class SpearThrowAnimation : SimpleAnimation
    {
        public SpearThrowAnimation(Vector2 goblinPosition, float imageScale) : base
            (
                Path.Combine("Battle", "Characters", "Enemies", "SpearGoblin", "Throw"), // Path to the frames
                goblinPosition,  // InitialPosition
                6,               // FramesCount
                6f,              // Frame Speed (F/s)
                1.5f,            // Last Frame Time before animation Ends (s)
                imageScale       // scale for the frame images in the animation
            )
        {
        }

        public override void UpdateCoordinates(Vector2 goblinPosition)
        {
            Coo = goblinPosition;
        }
    }
}
