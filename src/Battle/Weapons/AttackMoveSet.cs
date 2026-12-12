using Cyvatar.src.Battle.Warriors;
using Cyvatar.src.GameScenes;
using Cyvatar.src.Utils;
using Cyvatar.src.Utils.Animations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cyvatar.src.Battle.Weapons
{
    public class AttackMoveSet : IDisposable
    {
        #region Properties

        protected Enemy MoveSetOwner;

        protected List<Attack> MoveSet = new List<Attack>();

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
            MoveSetOwner.AttackingCooldownTime = ActiveAttack.CooldownTime;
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
                _activeAttackIndex = Utils.Random.RandInt(MoveSet.Count);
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
    }

    public abstract class FrameAttack : Attack
    {
        /// <summary>
        /// Animation of the Enemy warrior when he performs this attack.
        /// </summary>
        public FrameAnimation AttackAnimation;

        public FrameAttack(FrameAnimation attackAnimation, float cooldownTime) : base(cooldownTime)
        {
            AttackAnimation = attackAnimation;
        }

        public override void Reset()
        {
            base.Reset();
            AttackAnimation.Reset();
        }

        public override void UpdateCoordinates(Vector2 coo)
        {
            AttackAnimation.UpdateCoordinates(coo);
        }

        public override void Update(Enemy enemy)
        {
            AttackAnimation.Update();
        }

        public override void Draw()
        {
            AttackAnimation.Draw();
        }

        public override void Dispose()
        {
            AttackAnimation?.Dispose();
        }
    }
}
