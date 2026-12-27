using Cyvatar.src.Battle.Animations;
using Cyvatar.src.Battle.Attacks;
using Cyvatar.src.Battle.Effects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.IO;
using Cyvatar.src.Battle.Interactables;
using System;
using Cyvatar.src.Battle.Fields;


namespace Cyvatar.src.Battle.Warriors.Enemies.Goblins.Shaman
{
    public class FireBombAttack : SpellAttack
    {
        public FireBombAttack(Vector2 goblinCoo, float imageScale) : base(new FireBombSpellAnimation(goblinCoo, imageScale))
        {}

        protected override Interactable CreateMagicInteractable(Enemy enemy) 
        { 
            return new FireBomb(_Animation.SpellCoo, enemy.Y);
        }
    }


    internal class FireBombSpellAnimation : SpellAnimation
    {
        public FireBombSpellAnimation(Vector2 goblinPosition, float imageScale)
        {
            WarriorCastingAnimation = new SpellCastingAnimation(goblinPosition, imageScale);
            LaunchImage = GraphicManager.LoadImage(Path.Combine("Battle", "Characters", "Enemies", "ShamanGoblin", "Launch.png"), scale: imageScale);

            SummonAnimation = new FireBombCreationAnimation(GetFireBombCoordinates());
        }

        #region Methods

        public override void Reset()
        {
            base.Reset();
            SummonAnimation.Reset();
        }

        public override void UpdateCoordinates(Vector2 warriorPosition)
        {
            base.UpdateCoordinates(warriorPosition);
            SummonAnimation.Center = GetFireBombCoordinates();
        }

        private Vector2 GetFireBombCoordinates()
        {
            return new Vector2(Coo.X, Coo.Y + 100);
        }

        #endregion Methods
    }

    internal class FireBomb : ParabolicProjectile
    {
        private static Texture2D Image = GraphicManager.LoadImage(Path.Combine("Battle", "Weapons", "FireBomb", "FireBomb.png"), scale: 0.5f);
        private const float _speed = 1400;
        private static Damage _Damage = new Damage(80);

        public FireBomb(Vector2 initialCoo, int wY) : base(initialCoo, _speed, wY, OriginType.EnemyFire)
        {
            Movement.Coo = new Vector2(initialCoo.X - 20, initialCoo.Y + 50);
        }

        public override Rectangle GetHitbox()
        {
            if (MovementState == ParabolicProjectileState.GoingDown)
                return new Rectangle((int)Coo.X, (int)Coo.Y, 59, 30);

            return Rectangle.Empty;
        }

        public override void ApplyHitEffect(Warrior warrior)
        {
            if (State != InteractableState.On) return;

            Vector2 explosionCoo = FieldCell.GetCellCenterCoo(DestinationX, DestinationY);
            explosionCoo.X -= 100; 
            explosionCoo.Y -= 100;
            // The explosion animation is required only when hitting the player.
            // The lavafloor animation already has its explosion animation
            OffAnimation = new ExplosionAnimation(explosionCoo);

            warrior.TakeDamage(_Damage);
            Integrity = 0; // puts the interactable in OFF state
        }

        protected override void ONStateUpdate()
        {
            Movement.Update();

            if (MovementState == ParabolicProjectileState.AtDestination)
            {
                BattleField.SetDangerZone(DestinationX, DestinationY, false);
                // Since the LavaFloor effect will be spawned with an explosion animation, the Firebomb is removed before the explosion takes place
                Destroy();

                LavaFloorEffect lavaEffect = new LavaFloorEffect(DestinationX, DestinationY);
                BattleField.AddToBattleField(lavaEffect);
            }
        }

        protected override void OFFStateUpdate() 
        { 
            OffAnimation.Update();

            if (OffAnimation.HasEnded) BattleField.SetDangerZone(DestinationX, DestinationY, false);
        }


        protected override void ONStateDraw()
        {
            float rotation = (float)Math.Atan2(Movement.Speed.Y, Movement.Speed.X) -MathHelper.PiOver2;
            GraphicManager.Draw(Image, Coo, rotation, inDegrees:false);
        }

        public override void Dispose()
        {
            base.Dispose();
            Image?.Dispose();
        }
    }

    internal class FireBombCreationAnimation : MagicSummonAnimation
    {
        public FireBombCreationAnimation(Vector2 center) : 
            base(
                center,
                new List<Color> { Color.Red, Color.OrangeRed, Color.Yellow }
            )
        {
            Center = center;
        }
    }
}