using Cyvatar.src.GameScenes;
using Microsoft.Xna.Framework;


namespace Cyvatar.src.Utils.Animations
{
    public abstract class SimpleAnimation : FrameAnimation
    {
        protected float LastFrameWaitingTime = 0;
        protected readonly float LastFrameTotalWaitingTime;

        public SimpleAnimation(
            string framesPath,
            Vector2 initialPosition,
            int framesCount,
            float frameSpeed = 10,
            float lastFrameWaitingTime = 2,
            float imageScale = 1
            ) : base(framesPath, initialPosition, framesCount, frameSpeed, imageScale)
        {
            LastFrameTotalWaitingTime = lastFrameWaitingTime;
            Reset();
        }

        public override void Update()
        {
            if (_currentFrame == FrameCount - 1)
            {
                LastFrameWaitingTime -= GameScene.dt;
                // Only when the last frame has been displayed for a certain amount of time, the Animation is considered finished
                if (LastFrameWaitingTime <= 0)
                    HasEnded = true;
            }
            // If animation is ongoing, Advance animation
            else if (LastFrameWaitingTime == LastFrameTotalWaitingTime)
            {
                _currentFrame = _currentFrame + _frameSpeed * GameScene.dt;
                if (_currentFrame > FrameCount - 1)
                    _currentFrame = FrameCount - 1;
            }
        }

        public override void Reset()
        {
            base.Reset();
            LastFrameWaitingTime = LastFrameTotalWaitingTime;
            HasEnded = false;
        }
    }
}



/*
 *         public override void Update()
        {
            // If animation is ongoing, Advance animation
            if (CurrentFrame < FrameCount-1)
            {
                _currentFrame += _frameSpeed * GameScene.dt;
                if (_currentFrame > FrameCount - 1)
                    _currentFrame = FrameCount - 1;
            }
            
            if (CurrentFrame == FrameCount - 1)
            {
                LastFrameWaitingTime -= GameScene.dt;
                // Only when the last frame has been displayed for a certain amount of time, the Animation is considered finished
                if (LastFrameWaitingTime <= 0)
                    HasEnded = true;
            }
        }
 */