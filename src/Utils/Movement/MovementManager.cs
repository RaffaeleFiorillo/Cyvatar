using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using System.Threading.Tasks;

namespace Cyvatar.src.Utils.Movement
{
    public abstract class MovementManager
    {
        protected const float _gForce = 980f;

        public Vector2 Coo;
        public Vector2 Speed;

        public MovementManager(Vector2 coo, Vector2 speed)
        {
            Coo = coo;
            Speed = speed;
        }

        public abstract void Update();
    }
}
