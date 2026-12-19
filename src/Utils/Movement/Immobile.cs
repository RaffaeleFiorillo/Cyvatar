using Microsoft.Xna.Framework;


namespace Cyvatar.src.Utils.Movement
{
    /// <summary>
    /// This class is for Interactables (etc.) that don't move.
    /// The purpose of having this class managing the movement is to still have a pair of coordinates.
    /// </summary>
    public class Immobile : MovementManager
    {
        public Immobile(Vector2 coo) : base(coo, new Vector2()){}

        /// <summary>
        /// This methodo does nothing by design.
        /// </summary>
        public override void Update(){}
    }
}