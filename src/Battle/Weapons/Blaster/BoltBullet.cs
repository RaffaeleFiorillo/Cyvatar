using Cyvatar.src.GameScenes;
using Cyvatar.src.Utils;
using Cyvatar.src.Utils.Movement;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Cyvatar.src.Battle.Interactables;


namespace Cyvatar.src.Battle.Weapons.Blaster
{
    public class BoltBullet : BlasterBullet
    {
        public const string Name = "Bolt";
        private static string _framesPath = Path.Combine("Battle", "Weapons", "Blaster", "Bolt");
        protected new static readonly List<Texture2D> Frames = Enumerable.Range(0, 5).Select(
            i => GraphicManager.LoadImage(Path.Combine(_framesPath, $"{i}.png"), scale: 2.0f)
        ).ToList();
        private const int Speed = 300;      // Speed of the Bolt (pixel/Second)
        private const int FrameSpeed = 25;  // Time between each frame of the Bolt animation (Frame/Second)
        public const int EnergyCost = 30;  // Energy consumed by shooting a Bolt (Jolts)
        public const float CooldownTime = 3f; // Time to wait before the next Bolt can be shot (Seconds)

        /// <summary>
        /// Sound played when this bullet is created.
        /// </summary>
        private static Sound sound = new Sound(Path.Combine("Weapons", "BoltSound.wav"));

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pY">Player Y coordinate on the BattleField Cell Grid.</param>
        public BoltBullet(Vector2 playerCoo, int pY, int blasterLevel) : base(new Damage(60), pY)
        {
            Vector2 bulletCoo = GetBulletCoo(playerCoo, blasterLevel);
            Movement = new LinearMovement(bulletCoo, Speed);

            sound.Play();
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
