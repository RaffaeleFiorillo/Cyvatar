using Cyvatar.src.Battle.Attacks;
using Cyvatar.src.Battle.Interactables.Damagers;
using Cyvatar.src.GameScenes;
using Cyvatar.src.Utils;
using Cyvatar.src.Utils.Animations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace Cyvatar.src.Battle.Warriors
{
    public enum EnemyState
    {
        /// <summary>
        /// The idle state is the one that holds the logic to switch to the other States during the enemy's existence.
        /// Once the other state has ended, the enemy should return to Idle.
        /// </summary>
        Idle,

        /// <summary>
        /// The moving State should only be useful when the enemy has multy-step movements.
        /// Otherwise, the Idle state should be the one handling the movement.
        /// Some Enemies could even be able to perform movements while attacking.
        /// </summary>
        Moving,

        /// <summary>
        /// An enemy can be able to perform one or more attacks. 
        /// This state defines being in the process of performing said attacks.
        /// Some Enemies could even be able to perform movements while attacking.
        /// </summary>
        Attacking,

        /// <summary>
        /// This state indicates that the player has reached an HP of 0. 
        /// But being in this State does not necessarily mean that the enemy instance has been, or should be, removed from the Battle.
        /// The removal of the Enemy istance only happens when the IsDead property is set to true.
        /// </summary>
        Dead
    }

    public abstract class Enemy : Warrior
    {
        #region Properties

        /// <summary>
        /// This is a unique way to identify the Enemy (inside the BattleField.Enemies List).
        /// </summary>
        public Guid ID { get; private set; } = Guid.NewGuid();

        public EnemyState State = EnemyState.Idle;
        protected Texture2D IdleImage;

        protected static readonly string BaseImagesPath = Path.Combine("Battle", "Characters", "Enemies");

        protected static readonly Texture2D HpBarrBorder = GraphicManager.LoadImage(Path.Combine("Battle", "Characters", "Enemies", "HpBarrBorder.png"));
        protected Vector2 HpBorderCoo;
        protected Rectangle HpRectangle;
        protected Color HpColor = Color.Green;
        protected float MaxHp = 100;
        protected int HpMaxHeight = 100;

        protected AttackMoveSet MoveSet;
        protected float AttackingProbability;
        public float AttackingCooldownTime;

        /// <summary>
        /// Flag that indicates if the Enemy should be Removed from the Battle Field.
        /// </summary>
        new public bool IsDead { get => State == EnemyState.Dead && DeathAnimation.HasEnded; }
        protected SimpleAnimation DeathAnimation;

        protected float XMovingProbability = 0.025f;
        protected float YMovingProbability = 0.035f;
        protected float MovingCooldownTime;
        protected float MaxMovingCooldownTime = 1f;

        #endregion Properties

        protected Enemy(int x, int y, float hp) : base(x, y, hp, FieldSide.Enemy){}

        /// <summary>
        /// Updates the position of the Enemy's Hp Bar. Must be called at the end of every UpdateAfterMovement() method. 
        /// Remember to put it at the end of the method, so that it reflects the changes made to the Coo property.
        /// </summary>
        public abstract void UpdateHpBarPosition();

        /// <summary>
        /// Moving logic of the enemy
        /// </summary>
        /// <returns>true if the player has moved; false: if the player stayed in the same position</returns>
        protected abstract void Move();

        protected void RandomCroxMovement()
        {
            if (MovingCooldownTime > 0)
                return;

            if (Utils.Random.RandDouble() < YMovingProbability)
            {
                int newY = Utils.Random.RandDouble() > 0.5f ? Y-1 : Y+1;
                if (newY != Y && BattleField.IsAllowedOnCell(this, X, newY))
                {
                    Y = newY;
                    MovingCooldownTime = MaxMovingCooldownTime;
                    return;
                }
            }

            if (Utils.Random.RandDouble() < XMovingProbability)
            {
                int newX = Utils.Random.RandDouble() > 0.5f ? X-1 : X+1;
                if (newX != X && BattleField.IsAllowedOnCell(this, newX, Y))
                {
                    X = newX;
                    MovingCooldownTime = MaxMovingCooldownTime;
                }
            }
        }

        public override void AddHp(float value)
        {
            Hp += value;
            // Debug.WriteLine($"Hit! Remaining {Hp}");

            float hpPercentage = Hp / MaxHp;
            if (hpPercentage >= 0.75)
                HpColor = Color.Green;
            else if (hpPercentage >= 0.35)
                HpColor = Color.Orange;
            else
                HpColor = Color.Red;

            State = Hp <= 0 ? EnemyState.Dead : EnemyState.Idle;

            MoveSet?.EndAttackState();

            int originalBottom = HpRectangle.Bottom;
            HpRectangle.Height = (int)(hpPercentage * MaxHp);
            HpRectangle.Y = originalBottom - HpRectangle.Height;
        }

        public override void TakeDamageFrom(Damager damager)
        {
            float damageTaken = damager.DealsContinuousDamage ? damager.Damage * GameScene.dt : damager.Damage;
            if (HitValues.Count > 5) HitValues.RemoveAt(0);
            HitValues.Add(new HitValue((int)damageTaken, CreateRandomHitValuePosition()));  // Display the damage taken on the screen
            AddHp(-damageTaken);
        }

        public override void Update()
        {
            base.Update();

            MovingCooldownTime -= GameScene.dt;

            switch (State)
            {
                case EnemyState.Dead:
                    DeathAnimation.Update();
                    if (IsDead) BattleField.RemoveFromCell(this);
                    break;

                case EnemyState.Attacking:
                    MoveSet?.Update();
                    break;

                default:
                    // When not attacking, the Goblin can move at random
                    Move();
                    // When not attacking, the attacking cooldown progresses
                    AttackingCooldownTime -= GameScene.dt;
                    if (AttackingCooldownTime <= 0 && Utils.Random.RandDouble() <= AttackingProbability)
                    {
                        State = EnemyState.Attacking;
                    }
                    break;
            }
        }

        public override void Draw()
        {
            GraphicManager.DrawRectangle(HpRectangle, HpColor);
            GraphicManager.Screen.Draw(HpBarrBorder, HpBorderCoo, Color.White);

            switch (State)
            {
                case EnemyState.Dead:
                    // Debug.WriteLine("Is Dead");
                    DeathAnimation.Draw();
                    break;

                case EnemyState.Attacking:
                    MoveSet?.Draw();
                    break;

                default:
                    GraphicManager.Screen.Draw(IdleImage, Coo, Color.White);
                    break;
            }

            foreach (var hitValue in HitValues) hitValue.Draw();
        }

        public override void Dispose()
        {
            IdleImage?.Dispose();
            DeathAnimation?.Dispose();
            MoveSet?.Dispose();
            HpBarrBorder?.Dispose();
        }
    }
}
