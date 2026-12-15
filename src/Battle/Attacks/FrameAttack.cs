using Cyvatar.src.Battle.Warriors;
using Cyvatar.src.Utils.Animations;
using Microsoft.Xna.Framework;


namespace Cyvatar.src.Battle.Attacks
{
    /// <summary>
    /// Represents the execution of an attack by a frame animation.
    /// After the animation HasEnded, a specific Damager is created for the attack.
    /// </summary>
    public abstract class FrameAttack : Attack
    {
        /// <summary>
        /// Animation of the Enemy warrior when he performs this attack.
        /// </summary>
        public FrameAnimation AttackAnimation;

        public FrameAttack(FrameAnimation attackAnimation, float cooldownTime) : base(cooldownTime)
        {
            AttackAnimation = attackAnimation;
        }

        public override void Reset()
        {
            base.Reset();
            AttackAnimation.Reset();
        }

        public override void UpdateCoordinates(Vector2 coo)
        {
            AttackAnimation.UpdateCoordinates(coo);
        }

        public override void Update(Enemy enemy)
        {
            AttackAnimation.Update();
        }

        public override void Draw()
        {
            AttackAnimation.Draw();
        }

        public override void Dispose()
        {
            AttackAnimation?.Dispose();
        }
    }
}
