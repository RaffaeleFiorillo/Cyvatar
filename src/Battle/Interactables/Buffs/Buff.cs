using Cyvatar.src.Battle.Interactables.Damagers;
using Microsoft.Xna.Framework;
using System.IO;


namespace Cyvatar.src.Battle.Interactables.Buffs
{
    public abstract class Buff : Interactable
    {
        /// <summary>
        /// Base folder where the Interactable' images can be found.
        /// </summary>
        protected readonly string _baseImagePath = Path.Combine("Battle", "Buffs");

        /// <summary>
        /// Some Buffs are ethereal, others have a phisical form which can be collided with.
        /// This flag informs if the Buff is one type or the other.
        /// </summary>
        public bool HasCollision;

        public Rectangle HitBox { get => HasCollision ? GetHitbox() : Rectangle.Empty; }

        public Buff(OriginType origin, int z) : base(origin, z) { }

        public abstract Rectangle GetHitbox();

        public bool CollidesWith(Damager damager)
        {
            return GetHitbox().Intersects(damager.GetHitbox());
        }

        public abstract void ApplyEffect(Damager damager);
    }
}