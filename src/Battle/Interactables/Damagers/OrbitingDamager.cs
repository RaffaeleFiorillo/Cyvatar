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
                wY
            )
        {
            Vector2 coo = new Vector2(initialCoo.X, initialCoo.Y + 50);
            Movement = new OrbitingMovement(coo, Destination, speed, rotations);
            Z = 4;
        }

        public override void Draw()
        {
            GraphicManager.Draw(GetImage(), Coo, Color.White);
        }
    }
}
