using Cyvatar.src.Battle.Animations;
using Cyvatar.src.Battle.Warriors;
using Cyvatar.src.GameScenes;
using Cyvatar.src.Utils.Animations;
using Microsoft.Xna.Framework;
using System.IO;


namespace Cyvatar.src.Battle.Effects
{
    public class LavaFloorEffect: FieldCellEffect
    {
        /// <summary>
        /// Amount of Damage dealt every second to the Warrior that steps on the Cell where the effect was placed.
        /// </summary>
        private const float DamageSpeed = 5;

        public LavaFloorEffect(int x, int y) : base(x, y, 5)
        {
            CreationAnimation = new ExplosionAnimation(Coo);
            FadeOutAnimation = new LavaFadeOutAnimation(Coo);
            EffectAnimation = new LavaFloorAnimation(Coo);
        }

        public override void ApplyEffect(Warrior warrior)
        {
            warrior.AddHp(-DamageSpeed*BattleScene.dt);
        }
    }

    internal class LavaFloorAnimation : BoomerangAnimation
    {
        public LavaFloorAnimation(Vector2 cellPosition) : base
        (
            Path.Combine("Battle", "Effects", "Lava"),
            cellPosition,
            3,
            12,
            0.5f
        )
        {
            UpdateCoordinates(cellPosition);
        }

        /// <summary>
        /// Adjusts the position of the animation according to the position of the player.
        /// </summary>
        /// <param name="playerPosition"></param>
        public override void UpdateCoordinates(Vector2 coo)
        {
            Coo = coo;
        }

        public override void Update()
        {
            base.Update();
            if (HasEnded) Reset();
        }
    }

    internal class LavaFadeOutAnimation : SimpleAnimation
    {
        public LavaFadeOutAnimation(Vector2 cellPosition) : base
            (
                Path.Combine("Battle", "Effects", "Lava", "FadeOut"), // Path to the frames
                cellPosition,  // InitialPosition
                6,            // FramesCount
                15f,           // Frame Speed (F/s)
                0              // Last Frame Time before animation Ends (s)
            )
        {
        }

        public override void UpdateCoordinates(Vector2 coo){Coo = coo;}
    }
}
