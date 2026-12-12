using Microsoft.Xna.Framework;


namespace Cyvatar.src.Utils
{
    public interface IDrawable
    {
        /// <summary>
        /// This value defines the depth dimension of the object.
        /// It is useful to define in which order the objects appear in front (or behind) eachother.
        /// </summary>
        public float Z { get => (int)Coo.Y; }

        /// <summary>
        /// Pixel Coordinates that inform where, on the Screen, de IDrawable object will be displayed.
        /// </summary>
        public Vector2 Coo { get; set; }

        /// <summary>
        /// Displays the Drawable object on the Scereen.
        /// </summary>
        public void Draw();
    }
}