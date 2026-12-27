using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using Cyvatar.src.GameScenes;
using Cyvatar.src.Utils.Animations;
using Cyvatar.src.Utils;
using Cyvatar.src.Battle.Fields;


namespace Cyvatar.src.Battle.Warriors.Player
{
    public abstract class BasePlayer : Warrior
    {
        protected Dictionary<PlayerState, Texture2D> Images = new Dictionary<PlayerState, Texture2D>
        {
            {PlayerState.Idle, GraphicManager.LoadImage(Path.Combine("Battle","Characters","Player","Idle.png")) },
            {PlayerState.Charge, GraphicManager.LoadImage(Path.Combine("Battle","Characters","Player","Charging.png")) },
            // {PlayerState.Block, GraphicManager.LoadImage(Path.Combine("Battle","Characters","Player","Block.png")) },
            {PlayerState.Attack, GraphicManager.LoadImage(Path.Combine("Battle","Characters","Player","Magic.png")) },
        };
        protected PlayerState State = PlayerState.Idle;
        protected AuraCharge auraCharge;
        protected ForceFieldBarrier forceField;
        // Action mapping (button name → method)
        protected Dictionary<string, Action> PlayerActions;

        #region Stats

        public const float MaxHp = 100f;
        public float MaxEnergy { get; protected set; } = 100f;
        public float Energy { get; protected set; }
        public float MaxMana { get; protected set; } = 100f;
        public float Mana { get; protected set; } = 0f;
        public float MaxSkillPoints { get; protected set; } = 10f;
        public float SkillPoints { get; protected set; }

        #endregion Stats

        #region Movement

        protected float MovementEnergyCost = 10f;
        protected Timer MovementCooldown = new Timer(0.5f);

        #endregion Movement

        #region Energy

        /// <summary>
        /// Energy/second naturally gained when not in EnergyDepletionCooldown.
        /// </summary>
        protected float EnergyRegenerationSpeed = 15f;

        /// <summary>
        /// Amount of time to wait before Energy starts rising again.
        /// </summary>
        protected Timer EnergyDepletionCooldown = new Timer(2f);

        /// <summary>
        /// Energy/second consumed while blocking.
        /// </summary>
        protected float BlockEnergyConsumptionSpeed = 20f;

        /// <summary>
        /// Amount of time to wait before Energy starts rising again after performing an attack.
        /// </summary>
        protected Timer EnergyRegenerationAfterAttackCooldown = new Timer(1.5f);

        #endregion Energy

        #region Mana

        /// <summary>
        /// Mana/second gained while charging.
        /// </summary>
        protected float ManaChargingSpeed = 40f;

        /// <summary>
        /// Mana/second lost when not charging.
        /// </summary>
        protected float ManaDischargingSpeed = 20f;

        /// <summary>
        /// Allows the mana to stay in Max Mode for a certain amount of time before discharging.
        /// </summary>
        protected Timer MaxManaConservationTimer = new Timer(1.5f);

        #endregion Mana

        public BasePlayer() : base(2, 2, MaxHp, FieldSide.Player) // Starting grid position
        {
            Energy = MaxEnergy;
            SkillPoints = MaxSkillPoints;

            PlayerActions = new Dictionary<string, Action>
            {
                { "l1", Charge },
                { "r1", Attack },
                { "r2", Block }
            };

            auraCharge = new AuraCharge(Coo);
            forceField = new ForceFieldBarrier(Coo);
            HitBox = new Rectangle((int)Coo.X, (int)Coo.Y+100, 160, 120);

            _HitDisplayer?.UpdateCoordinates(X, Y + 1); // Y+1 Makes the hits appear higher
        }

        /// <summary>
        /// After the Player moves, some actions must be performed to him to reflect that action:
        /// 1 - The position of the player is based on a discrete X, Y coordinates system that locates him on the 8X4 BattleField Grid.
        ///     But those coordinates must be converted to pixel coordinates for him to be displayed on the Screen.
        ///     This method does the conversion, and is automatically called every time the X and/or Y coordinates of the player are changed;
        /// 2 - Decrease the energy of the player to reflect its usage AND add a cooldown for the next movement;
        /// 3 - Update the position of the animations associated to the player;
        /// 4 - Upate the Hitbox of the Player;
        /// 5 - Remove visual effects associated to the previous position;
        /// </summary>
        public override void UpdateAfterMovement()
        {
            Coo = new Vector2(20+X * 190, Y * -148 + 760);

            MovementCooldown.Reset();
            AddEnergy(-MovementEnergyCost);

            auraCharge?.UpdateCoordinates(Coo);
            forceField?.UpdateCoordinates(Coo);

            _HitDisplayer?.UpdateCoordinates(X, Y+1);  // Y+1 Makes the hits appear higher

            HitBox = new Rectangle((int)Coo.X, (int)Coo.Y + 100, 160, 120);
        }

        #region Stats Alteration
        // These will be properly implemented in the class AttackPlayer so that it can directly affect the HUD
        
        public abstract void AddEnergy(float value);
        public abstract void AddMana(float value);

        #endregion Stats Alteration

        #region Actions by Input

        /// <summary>
        /// This is the method that should be called in order to make the Player act according to the inputs.
        /// </summary>
        /// <param name="pressedButtons"></param>
        public virtual void Act(List<string> pressedButtons)
        {
            // Movement only allowed in idle or attack state
            if (State == PlayerState.Idle || State == PlayerState.Attack)
            {
                if (MovementCooldown.HasEnded && Energy > 0)
                {
                    if (Movement(pressedButtons))
                        return;
                }
            }

            // Process action buttons (L1, R1, R2...)
            foreach (string button in pressedButtons)
            {
                if (PlayerActions.ContainsKey(button))
                {
                    PlayerActions[button].Invoke();
                    return; // Only one action per frame
                }
            }

            // Return to idle if no special state is active
            if (State != PlayerState.SpecialAttack)
            {
                auraCharge.Stop();
                forceField.Stop();
                State = PlayerState.Idle;
            }
        }

        protected virtual bool Movement(List<string> pressedButtons)
        {
            int newY = pressedButtons.Contains("down") ? Y-1 : pressedButtons.Contains("up") ? Y+1 : Y;
            if (newY != Y && BattleField.IsAllowedOnCell(this, X, newY))
            {
                Y = newY;
                return true;
            }

            int newX = pressedButtons.Contains("left") ? X-1 : pressedButtons.Contains("right") ? X+1 : X;
            if (newX != X && BattleField.IsAllowedOnCell(this, newX, Y))
            {
                X = newX;
                return true;
            }

            return false;
        }

        protected virtual void Charge()
        {
            State = PlayerState.Charge;
            auraCharge.IsActive = true;
            forceField.Stop();

            if (Mana < MaxMana && auraCharge.IsCharging)
                AddMana(ManaChargingSpeed * GameScene.dt);

            if (Mana >= MaxMana)
            {
                Mana = MaxMana;
                auraCharge.IsAtMaxMana = true;
                MaxManaConservationTimer.Reset();
            }
        }

        protected virtual void Attack()
        {
            if (Energy <= 0 && EnergyDepletionCooldown.CompletionPercentage >= 0.5f)
            {
                State = PlayerState.Idle;
                EnergyDepletionCooldown.Update();
                return;
            }

            auraCharge.Stop();
            forceField.Stop();
            State = PlayerState.Attack;
        }

        protected virtual void Block()
        {
            auraCharge.Stop();

            if (Energy > 0)
            {
                State = PlayerState.Block;
                if (forceField.BarrierIsComplete)
                    AddEnergy(-BlockEnergyConsumptionSpeed * GameScene.dt);
                forceField.IsActive = true;
                return;
            }

            forceField.Stop();
            State = PlayerState.Idle;
            EnergyDepletionCooldown.Update();
        }

        #endregion Actions by Input

        public override void Update()
        {
            MovementCooldown.Update();
            EnergyDepletionCooldown.Update();
            EnergyRegenerationAfterAttackCooldown.Update();
            auraCharge.Update();
            forceField.Update();

            if (State != PlayerState.Charge)
            {
                MaxManaConservationTimer.Update();
                if (MaxManaConservationTimer.HasEnded)
                    AddMana(-ManaDischargingSpeed * GameScene.dt);
            }

            // Energy regeneration
            if (State != PlayerState.Block)
            {
                if (State == PlayerState.Attack && !EnergyRegenerationAfterAttackCooldown.HasEnded)
                    return;

                AddEnergy(EnergyRegenerationSpeed * GameScene.dt);
            }
        }

        public override void Draw()
        {
            // GraphicManager.DrawRectangle(HitBox, Color.Blue);
            if (Images.ContainsKey(State))
                GraphicManager.Draw(Images[State], Coo);

            if (State == PlayerState.Charge)
                auraCharge.Draw();
            else if (State == PlayerState.Block)
                forceField.Draw();
        }

        public override void Dispose()
        {
            foreach (var image in Images.Values)
                image?.Dispose();
            Images.Clear();

            auraCharge?.Dispose();
            forceField?.Dispose();
        }
    }

    #region Mana Aura Charging

    public class AuraCharge : IDisposable
    {
        public ChargingAnimation _animation;
        private Sound _sparkSound;
        private Sound _chargeSound;
        private Sound _maxAuraSound;
        public bool IsActive = false;
        private bool IsStart = true;
        private float _timeFromStart = 0;
        public bool IsCharging { get => _timeFromStart >= 0.25 && !IsAtMaxMana; }
        public bool IsAtMaxMana = false;

        public AuraCharge(Vector2 playerPosition)
        {
            _animation = new ChargingAnimation(playerPosition);
            _sparkSound = new Sound(Path.Combine("Player", "Aura", "AuraSpark.wav"));
            _chargeSound = new Sound(Path.Combine("Player", "Aura", "AuraCharge.wav"), isLoop: true);
            _maxAuraSound = new Sound(Path.Combine("Player", "Aura", "MaxAura.wav"), isLoop: true, volume:0.7f);
        }

        public void UpdateCoordinates(Vector2 playerPosition)
        {
            _animation.UpdateCoordinates(playerPosition);
        }

        public void Stop()
        {
            IsActive = false;
            IsStart = true;
            _timeFromStart = 0;
            IsAtMaxMana = false;
            _maxAuraSound.Stop();
            _sparkSound.Stop();
            _chargeSound.Stop();
            _animation?.Reset();
        }

        public void Update()
        {
            if (!IsActive) return;

            _animation.Update();
            _timeFromStart += GameScene.dt;

            // When the charging starts, and the Mana is not yet rising
            if (IsStart)
            {
                IsStart = false;
                _sparkSound.Play();
            }

            if (IsAtMaxMana)
            {
                _chargeSound.Stop();
                _maxAuraSound.Play();
            }
            // Charging Mana
            else if (IsCharging)
            {
                _chargeSound.Play();
                _maxAuraSound.Stop();
            }
        }

        public void Draw()
        {
            _animation.Draw();
        }

        public void Dispose()
        {
            _animation?.Dispose();
            _sparkSound?.Dispose();
            _chargeSound?.Dispose();
            _maxAuraSound?.Dispose();
        }
    }

    public class ChargingAnimation: LoopAnimation
    {
        public ChargingAnimation(Vector2 playerPosition) : base
        (
            Path.Combine("Battle", "Characters", "Player","Charging"),
            playerPosition,
            47,
            25,
            1.6f
        )
        {
            UpdateCoordinates(playerPosition);
        }

        /// <summary>
        /// Adjusts the position of the animation according to the position of the player.
        /// </summary>
        /// <param name="coo">Coordinates of the Player.</param>
        public override void UpdateCoordinates(Vector2 coo)
        {
            Coo = new Vector2(coo.X - 205, coo.Y - 195);
        }
    }

    #endregion Mana Aura Charging

    #region Force Field Barrier

    public class ForceFieldBarrier : IDisposable
    {
        public BarrierAnimation _barrierAnimation;
        public BlockingAnimation _blockingAnimation;
        private Sound _invokingSound;
        private Sound _maxBarrierSound;
        public bool IsActive = false;
        private bool IsStart = true;
        public bool BarrierIsComplete { get => _barrierAnimation.HasEnded; }

        public ForceFieldBarrier(Vector2 playerPosition)
        {
            _barrierAnimation = new BarrierAnimation(playerPosition);
            _blockingAnimation = new BlockingAnimation(playerPosition);
            _invokingSound = new Sound(Path.Combine("Player", "ForceField", "Invoking.wav"), isLoop: false, volume:0.8f);
            _maxBarrierSound = new Sound(Path.Combine("Player", "ForceField", "FullBarrier.wav"), isLoop: true, volume: 0.15f);
        }

        public void UpdateCoordinates(Vector2 playerPosition)
        {
            _barrierAnimation.UpdateCoordinates(playerPosition);
            _blockingAnimation.UpdateCoordinates(playerPosition);
        }

        public void Stop()
        {
            IsActive = false;
            IsStart = true;
            _maxBarrierSound.Stop();
            _invokingSound.Stop();
            _barrierAnimation?.Reset();
            _blockingAnimation?.Reset();
        }

        public void Update()
        {
            if (!IsActive) return;

            _blockingAnimation.Update();
            _barrierAnimation.Update();

            // When the charging starts, and the Mana is not yet rising
            if (IsStart)
            {
                IsStart = false;
                _invokingSound.Play();
            }

            if (BarrierIsComplete)
            {
                _invokingSound.Stop();
                _maxBarrierSound.Play();
            }
        }

        public void Draw()
        {
            _blockingAnimation.Draw();
            _barrierAnimation.Draw();  
        }

        public void Dispose()
        {
            _barrierAnimation?.Dispose();
            _blockingAnimation?.Dispose();
            _invokingSound?.Dispose();
            _maxBarrierSound?.Dispose();
        }
    }

    public class BarrierAnimation : SimpleAnimation
    {
        public BarrierAnimation(Vector2 playerPosition) : base
        (
            Path.Combine("Battle", "Characters", "Player", "ForceField"),
            playerPosition,
            5,
            10,
            0
        )
        {
            UpdateCoordinates(playerPosition);
        }

        /// <summary>
        /// Adjusts the position of the animation according to the position of the player.
        /// </summary>
        /// <param name="playerPosition">Current position of the player.</param>
        public override void UpdateCoordinates(Vector2 playerPosition)
        {
            Coo = new Vector2(playerPosition.X + 130, playerPosition.Y);
        }
    }

    public class BlockingAnimation : SimpleAnimation
    {
        public BlockingAnimation(Vector2 playerPosition) : base
        (
            Path.Combine("Battle", "Characters", "Player", "Blocking"),
            playerPosition,
            5,
            10,
            0,
            0.28f
        )
        {
            UpdateCoordinates(playerPosition);
        }

        /// <summary>
        /// Adjusts the position of the animation according to the position of the player.
        /// </summary>
        /// <param name="playerPosition">Current position of the player.</param>
        public override void UpdateCoordinates(Vector2 playerPosition)
        {
            Coo = new Vector2(playerPosition.X-10, playerPosition.Y -20);
        }
    }

    #endregion Force Field Barrier
}