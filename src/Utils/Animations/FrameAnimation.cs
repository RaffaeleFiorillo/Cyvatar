using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.IO;
using System.Linq;


namespace Cyvatar.src.Utils.Animations
{
    public abstract class FrameAnimation : Animation
    {
        protected List<Texture2D> _frames = new();
        public int CurrentFrame { get => (int)_currentFrame; }
        protected float _currentFrame { get; set; }
        protected readonly float _frameSpeed;
        public readonly int FrameCount;
        protected readonly string _framesPath;

        public Vector2 Coo { get; set; }

        public FrameAnimation(
            string framesPath,
            Vector2 initialPosition,
            int framesCount,
            float frameSpeed,
            float imageScale
            )
        {
            _framesPath = framesPath;
            FrameCount = framesCount;
            _frameSpeed = frameSpeed;
            Coo = initialPosition;

            _frames = Enumerable.Range(0, FrameCount).Select(
                i => GraphicManager.LoadImage(Path.Combine(_framesPath, $"{i}.png"), scale: imageScale)
            ).ToList();
            Reset();
        }

        public override void Reset()
        {
            _currentFrame = 0f;
        }

        public override void Draw()
        {
            GraphicManager.Screen.Draw(_frames[CurrentFrame], Coo, Color.White);
        }

        public override void Dispose()
        {
            foreach (var frame in _frames) frame.Dispose();
            _frames.Clear();
        }
    }
}
