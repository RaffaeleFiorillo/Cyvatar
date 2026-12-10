using Microsoft.Xna.Framework;
using System;


namespace Cyvatar.src.Utils.Animations
{
    public abstract class Animation : IDisposable
    {
        /// <summary>
        /// This must be internally set to true when the animation reaches an end (if not a loop).
        /// </summary>
        public bool HasEnded = false;

        public abstract void UpdateCoordinates(Vector2 coo);
        public abstract void Reset();
        public abstract void Update();
        public abstract void Draw();
        public abstract void Dispose();
    }
}
