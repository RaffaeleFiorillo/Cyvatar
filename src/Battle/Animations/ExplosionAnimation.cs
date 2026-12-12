using Cyvatar.src.Utils.Animations;
using Microsoft.Xna.Framework;
using System.IO;


namespace Cyvatar.src.Battle.Animations
{
    public class ExplosionAnimation : SimpleAnimation
    {
        public ExplosionAnimation(Vector2 cellPosition) : base
            (
                Path.Combine("Battle", "Weapons", "FireBomb", "Explosion"), // Path to the frames
                cellPosition,  // InitialPosition
                10,            // FramesCount
                frameSpeed: 12f,           // Frame Speed (F/s)
                0.1f,             // Last Frame Time before animation Ends (s)
                1
            )
        {
        }

        public override void UpdateCoordinates(Vector2 coo) { Coo = coo; }
    }
}
