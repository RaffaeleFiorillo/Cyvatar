using Cyvatar.src.Utils.Animations;
using Microsoft.Xna.Framework;
using System.IO;


namespace Cyvatar.src.Battle.Warriors.Enemies.Goblins.Shaman
{
    /// <summary>
    /// Animation where the Goblin performs the act of casting a Spell.
    /// </summary>
    public class SpellCastingAnimation : BoomerangAnimation
    {
        public SpellCastingAnimation(Vector2 goblinPosition, float imageScale) : base(
            Path.Combine("Battle", "Characters", "Enemies", "ShamanGoblin", "MagicInvocation"), // Path to the frames
            goblinPosition,  // InitialPosition
            3,               // FramesCount
            6f,              // Frame Speed (F/s)
            0.1f,
            imageScale       // scale for the frame images in the animation
        )
        {
        }

        public override void UpdateCoordinates(Vector2 coo)
        {
            Coo = coo;
        }
    }
}