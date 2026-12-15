using Cyvatar.src.GameScenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;


namespace Cyvatar.src.Battle.Interactables.Damagers
{
    public abstract class InvisibleDamager : Damager
    {
        protected Rectangle _hitBox;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="damage">Damage dealt in case the projectile hits a warrior on the target cell.</param>
        /// <param name="wY">Warrior's Cell Y coordinate on the BattleField Grid.</param>
        /// <param name="origin">Informs if the damager is on the player or enemy side.</param>
        public InvisibleDamager(OriginType origin, int wY, float damage, Vector2 referenceCoo) : base(origin, damage, 4-wY)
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
