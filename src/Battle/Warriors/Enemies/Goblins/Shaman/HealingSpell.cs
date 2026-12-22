using Cyvatar.src.Battle.Animations;
using Cyvatar.src.Battle.Attacks;
using Cyvatar.src.Battle.Interactables;
using Cyvatar.src.Utils.Animations;
using Cyvatar.src.Utils.Movement;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;


namespace Cyvatar.src.Battle.Warriors.Enemies.Goblins.Shaman
{
    public class HealingSpellAttack : SpellAttack
    {
        private HealingSpell spellReference;

        public HealingSpellAttack(Vector2 goblinCoo, float imageScale) : base(new HealingSpellAnimation(goblinCoo, imageScale))
        { }

        public override bool IsAvailable() { return BattleField.Enemies.Where(e => e.Hp < e.MaxHp).ToList().Count() > 0; }

        protected override Interactable CreateMagicInteractable(Enemy enemy)
        {
            spellReference = new HealingSpell(_Animation.SpellCoo, enemy.Y);
            return spellReference;
        }

        public override void Reset()
        {
            base.Reset();
            spellReference?.ChosenWarrior?.MovementIsFrozen = false;
        }
    }

    internal class HealingSpellAnimation : SpellAnimation
    {
        public HealingSpellAnimation(Vector2 goblinPosition, float imageScale)
        {
            WarriorCastingAnimation = new SpellCastingAnimation(goblinPosition, imageScale);
            LaunchImage = GraphicManager.LoadImage(Path.Combine("Battle", "Characters", "Enemies", "ShamanGoblin", "Launch.png"), scale: imageScale);

            SummonAnimation = new HealingSpellCreationAnimation(GetSpellCoordinates());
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
            SummonAnimation.Center = GetSpellCoordinates();
        }

        private Vector2 GetSpellCoordinates()
        {
            return new Vector2(Coo.X, Coo.Y + 100);
        }

        #endregion Methods
    }

    public class HealingSpell : Interactable
    {
        private static Texture2D Image = GraphicManager.LoadImage(Path.Combine("Battle", "Weapons", "HpUp.png"), scale:0.5f);
        private float HealingPower = 20;
        public static List<Color> Colors = new List<Color>() { Color.Green, Color.YellowGreen, Color.White };
        private Vector2 Destination;
        private int DestinationX;
        private int DestinationY;
        public Warrior ChosenWarrior { get => BattleField.Grid[DestinationX][DestinationY]?.warrior; }

        public HealingSpell(Vector2 spellCoo, int wY) : base(OriginType.EnemyFire, wY)
        {
            // First, a random Enemy is selected on the BattleField to receive the Spell
            Enemy randomEnemy = Utils.Random.ChooseRandom(BattleField.Enemies.Where(e => e.Hp < e.MaxHp));
            if (randomEnemy == null)
            {
                Destroy();
                OffAnimation = new HealingExplosionAnimation(spellCoo, goneBad: true);
            }
            else
            {
                DestinationX = randomEnemy.X;
                DestinationY = randomEnemy.Y;
                // The Destination of the Spell is set to be the center of the cell where the Enemy is currently at
                Destination = FieldCell.GetCellCenterCoo(randomEnemy.X, randomEnemy.Y);

                // The selected enemy is prevented from moving until it receives the shield
                randomEnemy.MovementIsFrozen = true;
                Y = randomEnemy.Y;

                Movement = new OrbitingMovement(spellCoo, Destination, 200, rotations: 2);
            }
        }

        public override void ApplyHitEffect(Warrior warrior)
        {
            if (Vector2.Distance(Coo, Destination) > 40) return;

            Vector2 explosionCoo = FieldCell.GetCellCenterCoo(DestinationX, DestinationY);

            if (ChosenWarrior != null)
            {
                OffAnimation = new HealingExplosionAnimation(explosionCoo);
                ChosenWarrior.AddHp(HealingPower);
            }
            else
            {
                OffAnimation = new HealingExplosionAnimation(explosionCoo, goneBad:true);
            }
            
        }

        public override Rectangle GetHitbox()
        {
            return Rectangle.Empty;
        }

        protected override void ONStateUpdate()
        {
            Movement.Update();

            if (Vector2.Distance(Coo, Destination) <= 40)
            {
                ApplyHitEffect(ChosenWarrior);
                Destroy();
            }
        }

        protected override void OFFStateUpdate()
        {
            OffAnimation.Update();
            if (OffAnimation.HasEnded)
            {
                ChosenWarrior.MovementIsFrozen = false;
            }
        }

        protected override void ONStateDraw()
        {
            GraphicManager.Draw(Image, Coo);
        }

        public override void Dispose()
        {
            base.Dispose();
            Image?.Dispose();
            ChosenWarrior?.MovementIsFrozen = false;
        }
    }

    internal class HealingExplosionAnimation : ParticleExplosionAnimation
    {
        private static List<Color> BadColors = new List<Color>() { Color.Black, Color.Gray, Color.White };

        public HealingExplosionAnimation(Vector2 position, bool goneBad=false) : base(
            position,
            2f, 
            200f,
            goneBad ? BadColors.ToArray() : HealingSpell.Colors.ToArray()
        )
        {   
        }
    }

    internal class HealingSpellCreationAnimation : MagicSummonAnimation
    {
        public HealingSpellCreationAnimation(Vector2 center) :
            base(
                center,
                HealingSpell.Colors
            )
        {
            Center = center;
        }
    }
}