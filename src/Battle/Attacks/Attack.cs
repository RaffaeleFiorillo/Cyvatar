using Cyvatar.src.Battle.Warriors;
using System;
using Cyvatar.src.Utils.Animations;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Cyvatar.src.Battle.Interactables;


namespace Cyvatar.src.Battle.Attacks
{
    /// <summary>
    /// Represents the act of performing an attack and therefore use a Damager.
    /// </summary>
    public abstract class Attack : IDisposable
    {
        /// <summary>
        /// Time the enemy has to wait after using this attack.
        /// </summary>
        public float CooldownTime;

        public bool HasEnded = false;

        public Attack(float cooldownTime)
        {
            CooldownTime = cooldownTime;
        }

        #region Methods

        /// <summary>
        /// If the Attack can be chosen amond the options of the Warrior's MoveSet.
        /// </summary>
        /// <returns></returns>
        public virtual bool IsAvailable() { return true; }

        public virtual void Reset()
        {
            HasEnded = false;
        }

        public abstract void UpdateCoordinates(Vector2 coo);

        /// <summary>
        /// This method should be called, by the AttackMoveset class that holds it.
        /// The call should be made every time the enemy is in the Attacking state until the attack has reached an end.
        /// </summary>
        /// <param name="enemy">The Enemy Warrior performing the attack.</param>
        public abstract void Update(Enemy enemy);

        public abstract void Draw();

        public abstract void Dispose();

        #endregion Methods
    }
}
