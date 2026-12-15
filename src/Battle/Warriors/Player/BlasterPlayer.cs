using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Cyvatar.src.GameScenes;
using Cyvatar.src.Battle.Weapons;
using Cyvatar.src.Battle.Interactables.Damagers;

namespace Cyvatar.src.Battle.Warriors.Player
{
    public class BlasterPlayer : AttackPlayer
    {
        public BlasterPlayer(): base(
            Path.Combine("Battle","Characters", "Player", "Shooting.png"),
            "Blaster",
            1,
            new string[] { BoltBullet.Name, ElectronBullet.Name, QuantumBullet.Name }
        )
        {
            UniquePropertiesInitialization();
        }

        // Additional initialization specific to BlasterPlayer
        protected override void UniquePropertiesInitialization()
        {
            UpdateWeaponCoo();
            AttackModes = new List<Action>{AttackMode1, AttackMode2, AttackMode3, AttackMode4};
        }

        // Updates weapon position
        protected override void UpdateWeaponCoo()
        {
            WeaponCoo = new Vector2(Coo.X + 135,Coo.Y + 55);
        }

        // Attack mode 1: Big Bolt of Electricity
        private void AttackMode1()
        {
            ShootingCurrentCooldownTime = BoltBullet.CooldownTime;
            BattleField.Damagers.Add(new BoltBullet(Coo, Y, WeaponLevel));
            AddEnergy(-BoltBullet.EnergyCost);
        }

        // Attack mode 2: Electron Bullet
        private void AttackMode2()
        {
            ShootingCurrentCooldownTime = ElectronBullet.CooldownTime;
            BattleField.Damagers.Add(new ElectronBullet(Coo, Y, WeaponLevel));
            AddEnergy(-ElectronBullet.EnergyCost);
        }

        // Attack mode 3: Quantum Bullet
        private void AttackMode3()
        {
            ShootingCurrentCooldownTime = QuantumBullet.CooldownTime;
            BattleField.Damagers.Add(new QuantumBullet(Coo, Y, WeaponLevel));
            AddEnergy(-QuantumBullet.EnergyCost);
        }

        // Attack mode 4: Not implemented yet
        private void AttackMode4()
        {
        }

        public override void TakeDamageFrom(Damager damager)
        {
            if (State == PlayerState.Block && forceField.BarrierIsComplete)
                return;

            float damageTaken = damager.DealsContinuousDamage ? damager.Damage * GameScene.dt : damager.Damage;

            // There cannot be more than 4 Hits displayed at once.
            if (HitValues.Count > 6) HitValues.RemoveAt(0);
            HitValues.Add(new HitValue(damageTaken, CreateRandomHitValuePosition(100, centerIsLeft:true)));  // Display the damage taken on the screen
            
            Hp -= damageTaken;
            AddHp(-damager.Damage);
        }

        protected override void Attack()
        {
            base.Attack();

            // There is a pause between each attack
            if (ShootingCurrentCooldownTime <= 0 && Energy > 0)
            {
                AttackModes[CurrentAttackMode]();
                AttackEnergyChargingCooldownTime = AttackEnergyChargingMaxTime;

                // Remove bullets that have left the screen
                BattleField.Damagers.RemoveAll(damager => damager.Coo.X >= GameSceneManager.ScreenWidth);
            }
        }

        public override void Update()
        {
            base.Update();
            // Reduce shooting cooldown
            ShootingCurrentCooldownTime -= GameScene.dt;
        }
    }
}
