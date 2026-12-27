using Cyvatar.src.Battle.Fields;
using Microsoft.Xna.Framework;


namespace Cyvatar.src.Battle.Interactables
{
    public abstract class TargetInteractable : Interactable
    {
        protected Vector2 Destination;
        protected int DestinationX;
        protected int DestinationY;

        public TargetInteractable(OriginType type, int wY) : base(type, wY) { SetRandomFieldDestination(wY); }

        protected virtual void SetRandomFieldDestination(int y)
        {
            DestinationX = Utils.Random.RandInt(5);
            DestinationY = y;

            Destination = FieldCell.GetCellCenterCoo(DestinationX, y);
        }
    }
}
