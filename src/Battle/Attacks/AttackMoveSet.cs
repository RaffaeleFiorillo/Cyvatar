using Cyvatar.src.Battle.Warriors;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;


namespace Cyvatar.src.Battle.Attacks
{
    public class AttackMoveSet : IDisposable
    {
        #region Properties

        protected Enemy MoveSetOwner;

        protected List<Attack> ActiveMoveSet { get => MoveSet.Where(a => a.IsAvailable()).ToList();}
        protected List<Attack> MoveSet { get; set; } = new List<Attack>();

        protected Attack ActiveAttack { get => MoveSet.Count > 0 ? MoveSet[_activeAttackIndex] : null; }
        protected int _activeAttackIndex = 0;
        protected bool HasChosenAttack = false;

        #endregion Properties

        /// <summary>
        /// The Childs of this class MUST add all their attacks in the MoveSet list, inside of their own constructor.
        /// </summary>
        /// <param name="moveSetOwner">The enemy that uses this Move Set.</param>
        public AttackMoveSet(Enemy moveSetOwner)
        {
            MoveSetOwner = moveSetOwner;
        }

        public virtual void EndAttackState()
        {
            // When the attack reaches an end, the Enemy goes back to the Idle state
            MoveSetOwner.State = MoveSetOwner.State == EnemyState.Attacking ? EnemyState.Idle : MoveSetOwner.State;
            // make the enemy wait a certain amount of time before attacking again
            MoveSetOwner.AttackCooldown.Reset(ActiveAttack.CooldownTime);
            HasChosenAttack = false;  // Next time the Enemy enters Attacking state, it chooses again between the available attacks.
            ActiveAttack.Reset();
        }

        public void UpdateCoordinates(Vector2 coo)
        {
            foreach (var attack in MoveSet) attack.UpdateCoordinates(coo);
        }

        public void Update()
        {
            if (MoveSet.Count == 0) 
                MoveSetOwner.State = MoveSetOwner.State == EnemyState.Attacking ? EnemyState.Idle : MoveSetOwner.State;

            // If an attack has not yet been chosen, then choose one.
            if (!HasChosenAttack)
            {
                _activeAttackIndex = Utils.Random.RandInt(ActiveMoveSet.Count);
                HasChosenAttack = true;
                // Debug.WriteLine($"Has chosen attack {_activeAttackIndex}");
            }

            ActiveAttack?.Update(MoveSetOwner);

            if (ActiveAttack != null && ActiveAttack.HasEnded) EndAttackState();
        }

        public void Draw()
        {
            ActiveAttack?.Draw();
        }

        public void Dispose()
        {
            foreach (var attack in MoveSet) attack.Dispose();
            MoveSet.Clear();
        }
    }
}