using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;
using System;
using Cyvatar.src.Battle.Interactables.Damagers;


namespace Cyvatar.src.Battle.Warriors
{
    public abstract class Warrior : IDisposable
    {
        #region Properties

        /// <summary>
        /// Informs on which side of the field this warrior stands (Player or Enemy)
        /// </summary>
        public FieldSide Side;

        /// <summary>
        /// Flag that indicates if the Warrior should be removed from the BattleField.
        /// It occurs when: Hp <= 0 AND DeathAnimation.HasEnded == true.
        /// </summary>
        public bool IsDead = false;

        /// <summary>
        /// Flag that indicates if the Warrior movement is active. 
        /// true: Warrior unable to move; false: Warrior is able to move;
        /// </summary>
        public bool MovementIsFrozen = false;

        public float Hp;

        /// <summary>
        /// Every item in this list is a number that represents a damage taken.
        /// It is useful to later display the numeric value on the screen.
        /// </summary>
        public List<HitValue> HitValues = new List<HitValue>();

        /// <summary>
        /// X coordinate of the FieldCell where the Warrior is standing.
        /// X increases Left -> Right on a range of [0; 9]
        /// </summary>
        public int X 
        {
            get => _X; 
            set 
            {
                BattleField.MoveToCell(this, value, Y);
                _X = value;
                UpdateAfterMovement(); 
            } 
        }
        private int _X;

        /// <summary>
        /// Y coordinate of the FieldCell where the Warrior is standing.
        /// Y increases Bottom -> Up on a range of [0; 3]
        /// </summary>
        public int Y
        {
            get => _Y; 
            set 
            {
                BattleField.MoveToCell(this, X, value);
                _Y = value;
                UpdateAfterMovement(); 
            } 
        }
        private int _Y;

        /// <summary>
        /// Pixel coordinates that allow to display the warrior's image on the screen.
        /// </summary>
        public Vector2 Coo;

        public Rectangle HitBox;

        #endregion Properties

        protected Warrior(int x, int y, float hp, FieldSide side)
        {
            X = x;
            Y = y;
            Hp = hp;
            Side = side;
        }

        #region Methods

        /// <summary>
        /// Converts the grid position (X, Y) into actual pixel coordinates on the screen.
        /// It is automatically called every time the values of X or Y are changed;
        /// </summary>
        public abstract void UpdateAfterMovement();

        /// <summary>
        /// This is the method used whenever some Entity wants to make changes on the Hp properties of the Warrior.
        /// </summary>
        /// <param name="value"></param>
        public abstract void AddHp(float value);

        public bool CollidesWith(Rectangle otherBounds)
        {
            return HitBox.Intersects(otherBounds);
        }

        /// <summary>
        /// Defines the logic of taking damage from a Damager.
        /// </summary>
        /// <param name="damager"></param>
        public abstract void TakeDamageFrom(Damager damager);

        /// <summary>
        /// This method creates a random coordinate to where a Hit value should be displayed.
        /// The coordinates are created within a certain radius from a given central point.
        /// </summary>
        /// <returns></returns>
        protected Vector2 CreateRandomHitValuePosition(int radius=40, bool centerIsLeft=false)
        {
            int xShift = Utils.Random.RandRange(10, radius) * (Utils.Random.RandDouble() > 0.5 ? -1 : 1);
            int yShift = Utils.Random.RandRange(10, (int)(radius * 0.25)) * (Utils.Random.RandDouble() > 0.5 ? -1 : 1);
            return new Vector2(
                Coo.X + (centerIsLeft ? -50 : 50) + xShift,
                Coo.Y + 50 + yShift
            );
        }

        /// <summary>
        /// Updates the warrior every frame.
        /// </summary>
        public virtual void Update()
        {
            foreach (HitValue hitValue in HitValues)
                hitValue.Update();

            // Remove all faded hits
            HitValues = HitValues.Where(hv => hv.Solidity > 0).ToList();
        }

        /// <summary>
        /// Draws the warrior.
        /// </summary>
        public abstract void Draw();

        public abstract void Dispose();

        #endregion Methods
    }
}
