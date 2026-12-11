using Cyvatar.src.Utils.Animations;
using Microsoft.Xna.Framework;
using System.IO;


namespace Cyvatar.src.Battle.Warriors.Enemies.Goblins.Archer
{
    public class ShootAnimation : SimpleAnimation
    {
        public ShootAnimation(Vector2 goblinPosition, float imageScale, float framespeed = 6f, float lastFrameTime = 1.5f) : base
            (
                Path.Combine("Battle", "Characters", "Enemies", "ArcherGoblin", "Shoot"), // Path to the frames
                goblinPosition,  // InitialPosition
                5,               // FramesCount
                6f,              // Frame Speed (F/s)
                lastFrameTime,   // Last Frame Time before animation Ends (s)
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
