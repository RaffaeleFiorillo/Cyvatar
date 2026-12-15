using Cyvatar.src.GameScenes;
using System;
using Microsoft.Xna.Framework;
using Cyvatar.src.Utils.Movement;


namespace Cyvatar.src.Battle.Interactables.Damagers
{
    public abstract class OrbitingDamager : TargetDamager
    {
        public OrbitingDamager(Vector2 initialCoo, float damage, float speed, int wY, OriginType origin, float rotations=3f) : 
            base
            (
                origin, 
                damage, 
                wY,
                4  // An orbiting projectile is always displayed on the last layer
            )
        {
            Vector2 coo = new Vector2(initialCoo.X, initialCoo.Y + 50);
            SetRandomFieldDestination(wY);
            Movement = new OrbitingMovementManager(coo, Destination, speed, rotations);
        }

        public override void Draw()
        {
            GraphicManager.Screen.Draw(GetImage(), Coo, Color.White);
        }
    }
}
