using Cyvatar.src.Battle.Animations;
using Cyvatar.src.Battle.Attacks;
using Cyvatar.src.Battle.Interactables;
using Cyvatar.src.Battle.Interactables.Buffs;
using Cyvatar.src.Battle.Interactables.Damagers;
using Cyvatar.src.Utils;
using Cyvatar.src.Utils.Movement;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;


namespace Cyvatar.src.Battle.Warriors.Enemies.Goblins.Shaman
{
    public class MagicShieldAttack : SpellAttack
    {
        public MagicShieldAttack(Vector2 goblinCoo, float imageScale) : base(new MagicShieldSpellAnimation(goblinCoo, imageScale))
        { }

        protected override Interactable CreateMagicInteractable(Enemy enemy)
        {
            return new MagicShield(_Animation.SpellCoo, enemy.Y);
        }
    }


    internal class MagicShieldSpellAnimation : SpellAnimation
    {
        public MagicShieldSpellAnimation(Vector2 goblinPosition, float imageScale)
        {
            WarriorCastingAnimation = new SpellCastingAnimation(goblinPosition, imageScale);
            LaunchImage = GraphicManager.LoadImage(Path.Combine("Battle", "Characters", "Enemies", "ShamanGoblin", "Launch.png"), scale: imageScale);

            SummonAnimation = new MagicShieldCreationAnimation(GetMagicShieldCoordinates());
        }

        #region Methods

        public override void Reset()
        {
            base.Reset();
            SummonAnimation = new MagicShieldCreationAnimation(GetMagicShieldCoordinates());
        }

        public override void UpdateCoordinates(Vector2 warriorPosition)
        {
            base.UpdateCoordinates(warriorPosition);
            SummonAnimation.Center = GetMagicShieldCoordinates();
        }

        private Vector2 GetMagicShieldCoordinates()
        {
            return new Vector2(Coo.X, Coo.Y + 100);
        }

        #endregion Methods
    }
    
    internal class MagicShield : Buff
    {
        private const float _speed = 200;
        private bool IsActive = false;
        private MagicBubbleAnimation EtherealFormAnimation;
        public static List<Color> Colors = new List<Color>() { Color.Blue, Color.AliceBlue, Color.White };
        private Vector2 _Destination;
        private Rectangle _HitBox;

        public MagicShield(Vector2 spellCoo, int wY) : base(OriginType.EnemyFire, wY)
        {
            // First, a random Enemy is selected on the BattleField to receive the shield
            Enemy randomEnemy =  Random.ChooseRandom(BattleField.Enemies);
            // The selected enemy is prevented from moving until it receives the shield
            randomEnemy.MovementIsFrozen = true;
            // The Destination of the Shield is set to be the center of the cell where the Enemy is currently at
            _Destination = FieldCell.GetCellCenterCoo(randomEnemy.X, randomEnemy.Y);

            // Vector2 animationCenterCoo = new Vector2(spellCoo.X-30, spellCoo.Y+30);
            EtherealFormAnimation = new MagicBubbleAnimation(spellCoo, 20, Colors, 15);
            Movement = new OrbitingMovement(spellCoo, _Destination, _speed, 5);

            Vector2 cellCoo = FieldCell.GetCellCoo(randomEnemy.X, randomEnemy.Y);
            _HitBox = new Rectangle((int)cellCoo.X, (int)cellCoo.Y, FieldCell.DangerZoneImage.Width, FieldCell.DangerZoneImage.Height);
        }

        public override Rectangle GetHitbox()
        {
            return _HitBox;
        }

        public override void ApplyEffect(Damager damager)
        {
            if (IsActive) damager.Destroy();
        }

        public override void Update()
        {
            if(!IsActive && Coo == _Destination)
            {
                // ActivationAnimation.Update();
                IsActive = true; // ActivationAnimation.HasEnded;
                HasCollision = true;

                return;
            }



            base.Update();
            EtherealFormAnimation.UpdateCoordinates(Coo);
            EtherealFormAnimation.Update();
        }

        public override void Draw()
        {
            if (IsActive)
            {
                GraphicManager.DrawRectangle(GetHitbox(), Color.Azure * 0.25f);
            }
            else
                EtherealFormAnimation.Draw();
        }

        public override void Dispose()
        {
            EtherealFormAnimation?.Dispose();
        }
    }
    
    internal class MagicShieldCreationAnimation : MagicSummonAnimation
    {
        public MagicShieldCreationAnimation(Vector2 center) :
            base(
                center,
                MagicShield.Colors
            )
        {
            Center = center;
        }
    }


    internal class MagicShieldOther : Buff
    {
        internal enum MagicShieldForm
        {
            Creation,
            Ethereal,
            Shield,
        }

        private MagicShieldForm _Form
        {
            get
            {
                if (!CreationAnimation.HasEnded) return MagicShieldForm.Creation;
                if (!_hasHit) return MagicShieldForm.Ethereal;
                return MagicShieldForm.Shield;
            }
        }

        private const float _speed = 200;
        private bool _hasHit = false;
        private MagicShieldCreationAnimation CreationAnimation;
        private MagicBubbleAnimation EtherealFormAnimation;
        // private MagicShieldAnimation ShieldFormAnimation:
        // private ShieldExpansionAnimation HitAnimation;

        public MagicShieldOther(Vector2 goblinCoo, int wY) : base(OriginType.EnemyFire, wY)
        {
            // First, a random Enemy is selected on the BattleField to receive the shield
            Enemy randomEnemy = Random.ChooseRandom(BattleField.Enemies);
            // The selected enemy is prevented from moving until it receives the shield
            randomEnemy.MovementIsFrozen = true;
            // The Destination of the Shield is set to be the center of the cell where the Enemy is currently at
            Vector2 destination = FieldCell.GetCellCenterCoo(randomEnemy.X, randomEnemy.Y);

            Movement = new OrbitingMovement(goblinCoo, destination, _speed, 5);

            Vector2 animationCenterCoo = new Vector2(goblinCoo.X - 30, goblinCoo.Y + 30);
            // CreationAnimation = new MagicShieldCreationAnimation(animationCenterCoo);
            EtherealFormAnimation = new MagicBubbleAnimation(animationCenterCoo, 20, MagicShield.Colors, 10);
            // ShieldFormAnimation = new MagicShieldAnimation(animationCenterCoo);
        }

        public override Rectangle GetHitbox()
        {
            return new Rectangle((int)Coo.X, (int)Coo.Y, 200, 200);
        }

        public override void ApplyEffect(Damager damager)
        {
            damager.Destroy();
        }

        public override void Update()
        {
            base.Update();

            switch (_Form)
            {
                case MagicShieldForm.Creation:
                    CreationAnimation.Update();
                    break;
                case MagicShieldForm.Ethereal:
                    EtherealFormAnimation.Update();
                    break;
                case MagicShieldForm.Shield:
                    //ShieldAnimation.Update();
                    break;
            }
        }

        public override void Draw()
        {
            switch (_Form)
            {
                case MagicShieldForm.Creation:
                    CreationAnimation.Draw();
                    break;
                case MagicShieldForm.Ethereal:
                    EtherealFormAnimation.Draw();
                    break;
                case MagicShieldForm.Shield:
                    //ShieldAnimation.Draw();
                    break;
            }
        }

        public override void Dispose()
        {
            CreationAnimation?.Dispose();
            EtherealFormAnimation?.Dispose();
            // ShieldFormAnimation?.Dispose();
            // HitAnimation?.Dispose();
        }
    }
}