using Cyvatar.src.GameScenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;


namespace Cyvatar.src.Battle.Weapons
{
    public abstract class InvisibleDamager : Damager
    {
        protected Rectangle _hitBox;

        public InvisibleDamager(OriginType origin, float damage, Vector2 referenceCoo) : base(origin, damage)
        {
            GenerateHitbox(referenceCoo);
        }


        /// <summary>
        /// This method creates the hitbox for the damager based on a set of coordinates.
        /// </summary>
        /// <param name="referenceCoo"></param>
        protected abstract void GenerateHitbox(Vector2 referenceCoo);

        public override Rectangle GetHitbox() { return _hitBox; }

        public void Destroy() { Integrity = 0; }

        public override void Update() { }

        protected override Texture2D GetImage()
        {
            throw new System.Exception("InvisibleDamager does not possess an Image to display");
        }

        public override void Draw()
        {
            // GraphicManager.DrawRectangle(_hitBox, Color.Red);
        }

        public override void Dispose(){}
    }
}
