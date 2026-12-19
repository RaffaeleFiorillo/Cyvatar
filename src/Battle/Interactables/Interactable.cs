using Cyvatar.src.Battle.Interactables.Damagers;
using Cyvatar.src.Utils.Movement;
using Microsoft.Xna.Framework;
using System;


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
        public int Z {
            get => _z == 1000 ? BattleField.RowCount - Y : _z; 
            set { _z = value; } 
        }
        private int _z = 1000;

        public int Y { get; set; }

        /// <summary>
        /// Defines if the Interactable affects the Player (EnemyFire) or an Enemy (FriendlyFire).
        /// </summary>
        public OriginType Origin;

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

                if (Integrity <= 0)
                    return true;

                return false;
            }
        }

        /// <summary>
        /// Component of an Interactable responsible for its movement.
        /// </summary>
        public MovementManager Movement;

        public Interactable(OriginType origin, int y) { Origin = origin; Y = y; }

        /// <summary>
        /// The base update only handles the movement. Other behaviours should be on the childs' side.
        /// </summary>
        public virtual void Update() { Movement.Update(); }

        public abstract void Draw();

        public abstract void Dispose();
    }
}