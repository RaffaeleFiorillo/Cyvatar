using Cyvatar.src.GameScenes;
using Microsoft.Xna.Framework;


namespace Cyvatar.src.Utils.Animations
{
    public class LoopAnimation : FrameAnimation
    {
        private bool _firstLoop = true;

        public LoopAnimation
            (
                string framesPath,
                Vector2 initialPosition,
                int framesCount,
                float frameSpeed = 10,
                float imageScale = 1
            ) : base(framesPath, initialPosition, framesCount, frameSpeed, imageScale)
        { }

        public override void UpdateCoordinates(Vector2 coo) { }

        public override void Update()
        {
            // Avoid displaying the empty frames (0 and 1) after the first loop
            if (!_firstLoop && _currentFrame < 2f)
                _currentFrame = 2f;
            // After frame 2 we consider the animation past the first loop
            else if (_currentFrame > 2f)
                _firstLoop = false;

            // Advance animation withing the boundaries of the existing frames
            _currentFrame = (_currentFrame + _frameSpeed * GameScene.dt) % _frames.Count;
        }

        public override void Reset()
        {
            base.Reset();
            _firstLoop = true;
        }
    }
}
