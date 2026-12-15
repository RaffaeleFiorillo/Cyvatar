using Cyvatar.src.Battle.Warriors.Enemies.Goblins.Shaman;
using Cyvatar.src.GameScenes;
using Cyvatar.src.Utils.Animations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;


namespace Cyvatar.src.Battle.Animations
{
    public enum SpellAnimationState
    {
        Charging,
        Launching
    }

    /// <summary>
    /// This class represents the general full process of casting a spell.
    /// The process is divided into two phases: Charging and Launching.
    /// Turing the Charging process, the caster displays Two simulaneous animations, one for the warrior making casting the spell and one for the Magic Build Up.
    /// Once the Magic Build Up reaches the end (HasEnded), the Launching phase begins.
    /// In this phase, the warrior launching animation is displayed and the Damager/Effect that represents the spell starts its behaviour.
    /// Once the launching animation ends, the SpellAnimation also ends.
    /// </summary>
    public class SpellAnimation : Animation
    {
        #region Properties

        public SpellAnimationState State = SpellAnimationState.Charging;
        protected Vector2 Coo { get => WarriorCastingAnimation.Coo; }

        /// <summary>
        /// Position where the spell object (Damager/Effect) is first placed on the Battle Field.
        /// NOTE: After the instanciation, the spell behaviour is beyond the SpellAnimation control.
        /// </summary>
        public Vector2 SpellCoo { get => SummonAnimation.Center + new Vector2(0, -30); }

        /// <summary>
        /// Animation where the Warrior performs the act of casting the Spell.
        /// </summary>
        protected SpellCastingAnimation WarriorCastingAnimation;

        /// <summary>
        /// The image of the warrior launching the spell to its target.
        /// </summary>
        protected Texture2D LaunchImage;

        /// <summary>
        /// Animation in which the magic Damager/Effect is summoned.
        /// </summary>
        protected MagicSummonAnimation SummonAnimation;

        /// <summary>
        /// Amount of time that the Warrior's LaunchImage stays on before the Spell casting process is considered done.
        /// </summary>
        protected const float TimeInLaunchState = 1;
        protected float TimeLeftInLaunchState = TimeInLaunchState;

        #endregion Properties

        #region Methods

        public override void Reset()
        {
            WarriorCastingAnimation.Reset();
            HasEnded = false;
            State = SpellAnimationState.Charging;

            TimeLeftInLaunchState = TimeInLaunchState;
        }

        public override void UpdateCoordinates(Vector2 warriorPosition)
        {
            WarriorCastingAnimation.UpdateCoordinates(warriorPosition);
        }

        public override void Update()
        {
            switch (State)
            {
                case SpellAnimationState.Charging:
                    WarriorCastingAnimation.Update();
                    if (WarriorCastingAnimation.HasEnded) WarriorCastingAnimation.Reset();
                    SummonAnimation.Update();

                    if (SummonAnimation.HasEnded) State = SpellAnimationState.Launching;
                    break;

                case SpellAnimationState.Launching:
                    TimeLeftInLaunchState -= GameScene.dt;
                    HasEnded = TimeLeftInLaunchState <= 0;
                    break;
            }
        }

        public override void Draw()
        {
            switch (State)
            {
                case SpellAnimationState.Charging:
                    WarriorCastingAnimation.Draw();
                    SummonAnimation.Draw();
                    break;

                case SpellAnimationState.Launching:
                    GraphicManager.Screen.Draw(LaunchImage, Coo, Color.White);
                    break;
            }
        }

        public override void Dispose()
        {
            WarriorCastingAnimation?.Dispose();
            SummonAnimation?.Dispose();
            LaunchImage?.Dispose();
        }

        #endregion Methods
    }
}