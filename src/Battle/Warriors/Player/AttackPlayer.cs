using Cyvatar.src.Battle.Weapons;
using Cyvatar.src.Utils;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;

namespace Cyvatar.src.Battle.Warriors.Player
{
    public abstract class AttackPlayer : BasePlayer
    {
        #region Weapon

        public string WeaponName;
        public int WeaponLevel;
        protected Texture2D WeaponImage;
        protected Vector2 WeaponCoo = Vector2.Zero;
        protected bool DisplayWeapon = false;

        #endregion

        #region Attack

        public List<Action> AttackModes = new();
        public string[] AttackModesNames;
        public int AvailableAttackModes = 2;          // last available index
        public int CurrentAttackMode = 0;
        public bool AlreadySwitchedAttackMode = false;

        public float ShootingTotalCooldown = 1.0f;
        public float ShootingCurrentCooldownTime = 0f;

        private Sound _switchAttackModeSound = new Sound(Path.Combine("Player", "ChangeAmmoSound.wav"));

        #endregion

        #region HUD

        protected HUD Hud;

        #endregion  

        public AttackPlayer(string attackPoseImagePath, string weaponName, int weaponLevel, string[] attackModesNames)
            : base()
        {
            WeaponName = weaponName;
            WeaponLevel = weaponLevel;
            AttackModesNames = attackModesNames;

            // Load attack pose (overrides the default "attack" image)
            // You should load this properly with your content loading system
            Images[PlayerState.Attack] = GraphicManager.LoadImage(Path.Combine("Battle", "Characters", "Player", "Shooting.png"));

            // Load weapon image
            WeaponImage = GraphicManager.LoadImage(Path.Combine("Battle", "Weapons", $"{weaponName}", $"{weaponLevel}.png"), scale: 0.6f);

            Hud = new HUD(this);
        }

        /// <summary>
        /// Must be called at the end of the constructor of any class that inherits from AttackPlayer.
        /// Used to initialize weapon_coo and attack_modes.
        /// </summary>
        protected abstract void UniquePropertiesInitialization();

        /// <summary>
        /// Every child must implement how the weapon position is updated when the player moves.
        /// </summary>
        protected abstract void UpdateWeaponCoo();

        public override void AddHp(float value)
        {
            Hp = MathHelper.Clamp(Hp + value, 0, MaxHp);
            Hud?.UpdateHp();
        }

        public override void AddEnergy(float value)
        {
            // Ignore positive energy gain while depletion cooldown is active
            if (EnergyDepletionCooldown > 0 && value > 0)
                return;

            float oldEnergy = Energy;
            Energy = MathHelper.Clamp(Energy + value, 0, MaxEnergy);

            // Start cooldown when energy reaches 0
            if (oldEnergy > 0 && Energy <= 0)
            {
                EnergyDepletionCooldown = EnergyDepletionTotalCooldown;
            }

            Hud?.UpdateEnergy();
        }

        public override void AddMana(float value)
        {
            Mana = MathHelper.Clamp(Mana + value, 0, MaxMana);
            Hud?.UpdateMana();
        }

        protected override bool Movement(List<string> pressedButtons)
        {
            bool hasMoved = base.Movement(pressedButtons);

            if (hasMoved)
                UpdateWeaponCoo();

            return hasMoved;
        }

        public override void Act(List<string> pressedButtons)
        {
            // Switch attack mode with L2
            if (pressedButtons.Contains("l2"))
            {
                // Only Switch to the next attack mode if the L2 button has been released
                if (!AlreadySwitchedAttackMode)
                {
                    CurrentAttackMode = (CurrentAttackMode + 1) % (AvailableAttackModes + 1);
                    _switchAttackModeSound.Play();
                    AlreadySwitchedAttackMode = true;
                }
            }
            else
            {
                _switchAttackModeSound.Stop();
                AlreadySwitchedAttackMode = false;
            }
                

            base.Act(pressedButtons);
        }

        public override void Update()
        {
            base.Update();
            _HitDisplayer.Update();
        }

        public override void Draw()
        {
            // Draw HUD first
            Hud?.Draw();

            // Draw player body
            base.Draw();

            // Draw weapon when attacking
            if (State == PlayerState.Attack && WeaponImage != null)
                GraphicManager.Draw(WeaponImage, WeaponCoo);

            _HitDisplayer.Draw();
        }

        public override void Dispose()
        {
            base.Dispose();

            _switchAttackModeSound?.Dispose();
            WeaponImage?.Dispose();
            Hud?.Dispose();
        }
    }
}
