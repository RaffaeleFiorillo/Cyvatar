using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Cyvatar.src.Utils.Movement;


namespace Cyvatar.src.Battle.Interactables
{
    public abstract class Interactable : IDisposable
    {
        /// <summary>
        /// Position in (pixelsX, pixelsY).
        /// </summary>
        public Vector2 Coo { get => Movement?.Coo ?? Vector2.Zero; }

        /// <summary>
        /// The depth of the Damager. Allows to know the order to display the Damager on the Field.
        /// </summary>
        public int Z;

        /// <summary>
        /// Defines if the Interactable affects the Player (EnemyFire) or an Enemy (FriendlyFire).
        /// </summary>
        public OriginType Type;

        /// <summary>
        /// When Integrity reaches 0, it means the Interactable has been destroyed.
        /// </summary>
        protected float Integrity = 1;

        /// <summary>
        /// If this Flag is set to true, the Interactable should be eliminated from the BattleField respective list.
        /// In other words when ToBeDeleted = True it ceases to exist.
        /// </summary>
        public bool ToBeDeleted
        {
            get
            {
                if (Coo.X > GameSceneManager.ScreenWidth || Coo.X < -100)
                    return true;

                if (Coo.Y > GameSceneManager.ScreenHeight)
                    return true;

                if (Integrity <= 0)
                    return true;

                return false;
            }
        }

        public MovementManager Movement;

        public virtual void Update() { Movement.Update(); }

        public abstract void Draw();

        public abstract void Dispose();
    }
}
