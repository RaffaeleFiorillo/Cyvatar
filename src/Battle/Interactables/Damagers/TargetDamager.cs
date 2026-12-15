using Microsoft.Xna.Framework;


namespace Cyvatar.src.Battle.Interactables.Damagers
{
    public abstract class TargetDamager : Damager
    {
        protected Vector2 Destination;
        protected int DestinationX;
        protected int DestinationY;
        protected Vector2 Speed;

        public TargetDamager(OriginType type, float damage, int wY, int z) : base(type, damage, z) { SetRandomFieldDestination(wY); }

        protected virtual void SetRandomFieldDestination(int y)
        {
            DestinationX = Utils.Random.RandInt(5);
            DestinationY = y;

            Destination = FieldCell.GetCellCenterCoo(DestinationX, y);
        }
    }
}
