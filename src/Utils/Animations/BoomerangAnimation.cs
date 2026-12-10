using Cyvatar.src.GameScenes;
using Microsoft.Xna.Framework;


namespace Cyvatar.src.Utils.Animations
{
    /// <summary>
    /// This class implements an animation where the frames go from start to end and then go backwards from the end to the start.
    /// It is possible to customize a pausing interval, before the animation goes backwards.
    /// </summary>
    public abstract class BoomerangAnimation : FrameAnimation
    {
        protected float LastFrameWaitingTime = 0;
        protected readonly float LastFrameTotalWaitingTime;
        public bool GoingForward = true;
        public bool AtMiddlePoint = false;

        public BoomerangAnimation(
            string framesPath,
            Vector2 initialPosition,
            int framesCount,
            float frameSpeed = 10,
            float lastFrameWaitingTime = 0,
            float imageScale = 1
        ) : base(framesPath, initialPosition, framesCount, frameSpeed, imageScale)
        {
            LastFrameTotalWaitingTime = lastFrameWaitingTime;
            Reset();
        }

        public override void Update()
        {
            if (HasEnded)
                return;

            if (GoingForward)
            {
                _currentFrame += _frameSpeed * GameScene.dt;

                if (_currentFrame >= FrameCount - 1)
                {
                    _currentFrame = FrameCount - 1;
                    GoingForward = false;
                }
                return;
            }

            AtMiddlePoint = true;

            LastFrameWaitingTime -= GameScene.dt;
            if (LastFrameWaitingTime <= 0)
            {
                AtMiddlePoint = false;
                _currentFrame -= _frameSpeed * GameScene.dt;

                if (_currentFrame <= 0)
                {
                    _currentFrame = 0;
                    HasEnded = true;
                }
            }
        }

        public override void Reset()
        {
            base.Reset();
            GoingForward = true;
            AtMiddlePoint = false;
            LastFrameWaitingTime = LastFrameTotalWaitingTime;
            HasEnded = false;
        }
    }
}
