using Cyvatar.src.Battle.Interactables;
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
    public class ElectronBullet : BlasterBullet
    {
        public const string Name = "Electron";
        private static string _framesPath = Path.Combine("Battle", "Weapons", "Blaster", "Electron");
        protected new static readonly List<Texture2D> Frames = Enumerable.Range(0, 6).Select(
            i => GraphicManager.LoadImage(Path.Combine(_framesPath, $"{i}.png"), scale: 2.0f)
        ).ToList();
        private static int Speed = 1000;      // Speed of the Bolt (pixel/Second)
        private static int FrameSpeed = 20;  // Time between each frame of the Bolt animation (Frame/Second)
        public static int EnergyCost = 1;  // Energy consumed by shooting a Bolt (Jolts)
        public static float CooldownTime = 0.06f; // Time to wait before the next Bolt can be shot (Seconds)

        /// <summary>
        /// Sound played when this bullet is created.
        /// </summary>
        private static Sound sound = new Sound(Path.Combine("Weapons", "ElectronSound.wav"));

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pY">Player Y coordinate on the BattleField Cell Grid.</param>
        public ElectronBullet(Vector2 playerCoo, int pY, int blasterLevel) : base(new Damage(1), pY)
        {
            sound.Stop();

            Vector2 bulletCoo = GetBulletCoo(playerCoo, blasterLevel);
            Movement = new LinearMovement(bulletCoo, Speed);

            sound.Play();
        }

        public override Rectangle GetHitbox()
        {
            // Example: adjust these values to match the sprite size
            return new Rectangle((int)Coo.X + 10, (int)Coo.Y + 20, 20, 20);
        }

        protected override void ONStateUpdate()
        {
            Movement.Update();
            CurrentFrame = (CurrentFrame + FrameSpeed * GameScene.dt) % Frames.Count;
        }

        protected override void ONStateDraw()
        {
            GraphicManager.Draw(Frames[(int)CurrentFrame], Coo);
        }
    }
}
