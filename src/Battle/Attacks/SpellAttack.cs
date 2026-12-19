using Cyvatar.src.Battle.Animations;
using Cyvatar.src.Battle.Interactables;
using Cyvatar.src.Battle.Interactables.Buffs;
using Cyvatar.src.Battle.Interactables.Damagers;
using Cyvatar.src.Battle.Warriors;
using Microsoft.Xna.Framework;


namespace Cyvatar.src.Battle.Attacks
{
    public abstract class SpellAttack : Attack
    {
        protected bool _hasAttacked = false;

        protected SpellAnimation _Animation;

        public SpellAttack(SpellAnimation animation) : base(2)
        {
            _Animation = animation;
        }

        /// <summary>
        /// Create an instance of an Interactable associated to the specific SpellAttack.
        /// </summary>
        protected abstract Interactable CreateMagicInteractable(Enemy enemy);

        public override void UpdateCoordinates(Vector2 coo)
        {
            _Animation.UpdateCoordinates(coo);
        }

        public override void Reset()
        {
            base.Reset();
            _Animation.Reset();
            _hasAttacked = false;
        }

        public override void Update(Enemy enemy)
        {
            HasEnded = _Animation.HasEnded;

            // If the animation is in Launching State, if the spear hasn't been thrown yet, it throws it
            if (_Animation.State == SpellAnimationState.Launching && !_hasAttacked)
            {
                var interactable = CreateMagicInteractable(enemy);

                if (interactable is Damager)
                    // Adds the FireBomb to the list of damagers in the Battle Field
                    BattleField.Damagers.Add((Damager)interactable);
                else if (interactable is Buff)
                    // Adds the FireBomb to the list of damagers in the Battle Field
                    BattleField.Buffs.Add((Buff)interactable);
                _hasAttacked = true;  // inform that the spear has been thrown
            }

            _Animation.Update();
        }

        public override void Draw()
        {
            _Animation.Draw();
        }

        public override void Dispose()
        {
            _Animation?.Dispose();
        }
    }
}
