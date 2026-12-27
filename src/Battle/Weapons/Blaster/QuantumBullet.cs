using Cyvatar.src.Battle.Fields;
using Cyvatar.src.Battle.Interactables;
using Cyvatar.src.Battle.Warriors;
using Cyvatar.src.GameScenes;
using Cyvatar.src.Utils;
using Cyvatar.src.Utils.Movement;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.IO;
using System.Linq;


namespace Cyvatar.src.Battle.Weapons.Blaster
{
    public class QuantumBullet : BlasterBullet
    {
        public const string Name = "Quantum";
        private static string _framesPath = Path.Combine("Battle", "Weapons", "Blaster", "Quantum");
        public new static readonly List<Texture2D> Frames = Enumerable.Range(0, 7).Select(
            i => GraphicManager.LoadImage(Path.Combine(_framesPath, $"{i}.png"), scale: 2.0f)
        ).ToList();
        private static int Speed = 300;      // Speed of the Bolt (pixel/Second)
        private static int FrameSpeed = 25;  // Time between each frame of the Bolt animation (Frame/Second)
        public static int EnergyCost = 30;  // Energy consumed by shooting a Bolt (Jolts)
        public static float CooldownTime = 3f; // Time to wait before the next Bolt can be shot (Seconds)

        /// <summary>
        /// Sound played when this bullet is created.
        /// </summary>
        private static Sound sound = new Sound(Path.Combine("Weapons", "QuantumSound.wav"));

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pY">Player Y coordinate on the BattleField Cell Grid.</param>
        public QuantumBullet(Vector2 playerCoo, int pY, int blasterLevel) : base(new Damage(100, true), pY)
        {
            Vector2 bulletCoo = GetBulletCoo(playerCoo, blasterLevel);
            Movement = new QuantumMovement(this, bulletCoo, Speed);

            sound.Play();
        }

        public override void ApplyHitEffect(Warrior warrior)
        {
            warrior.TakeDamage(_Damage);
        }

        protected override void ONStateUpdate()
        {
            CurrentFrame += FrameSpeed * GameScene.dt;
            Movement.Update();
        }

        protected override void ONStateDraw()
        {
            GraphicManager.Draw(Frames[(int)CurrentFrame], Coo);
        }
    }

    internal class QuantumMovement : MovementManager
    {
        private QuantumBullet Owner;

        public QuantumMovement(QuantumBullet owner, Vector2 coo, float speed) : base(coo, new Vector2(speed, 0))
        {
            Owner = owner;
        }

        public override void Update()
        {
            Coo += Speed * GameScene.dt;
            if (Owner.CurrentFrame < QuantumBullet.Frames.Count - 1)
                return;
            else if (Random.RandDouble() > 0.75f)
            {
                Owner.Y = Random.RandInt(4);  // Quantum bullet can switch between the 4 rows at random
                // Quantum bullet is placed on the center of the cell. X can be zero because it is irrelevant
                Coo.Y = FieldCell.GetCellCenterCoo(0, Owner.Y).Y - 30; 
                Owner.CurrentFrame = 0;
            }
            else
                Owner.CurrentFrame = 0;
        }
    }
}
