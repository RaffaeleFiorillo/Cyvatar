using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using Cyvatar.src.GameScenes;
using Cyvatar.src.Utils;
using Cyvatar.src.Battle.Interactables.Damagers;
using Cyvatar.src.Battle.Interactables;
using System.Net;


namespace Cyvatar.src.Battle.Weapons
{
    public abstract class BlasterBullet: Damager
    {
        // Current animation frame
        public new Vector2 Coo;
        public float CurrentFrame { get; set; } = 0;
        protected static readonly List<Texture2D> Frames;

        protected BlasterBullet(Vector2 playerCoo, int blasterLevel, float damage, int pY) : base(OriginType.FriendlyFire, damage, 4-pY)
        {
            Coo = new Vector2(playerCoo.X+180 + 30*blasterLevel, playerCoo.Y + 85);
        }

        public override Rectangle GetHitbox()
        {
            // Example: adjust these values to match the sprite size
            return new Rectangle((int)Coo.X+8, (int)Coo.Y+10, 50, 50);
        }

        // Draw bullet using MonoGame's SpriteBatch
        public override void Draw()
        {
            // GraphicManager.DrawRectangle(GetHitbox(), Color.Red);
            GraphicManager.Screen.Draw(GetImage(), Coo, Color.White);  
        }

        public override void Dispose()
        {
            foreach (var frame in Frames) frame.Dispose();
            Frames.Clear();
        }
    }

    public class BoltBullet : BlasterBullet
    {
        public const string Name = "Bolt";
        private static string _framesPath = Path.Combine("Battle", "Weapons", "Blaster", "Bolt");
        protected new static readonly List<Texture2D> Frames = Enumerable.Range(0, 5).Select(
            i => GraphicManager.LoadImage(Path.Combine(_framesPath, $"{i}.png"), scale: 2.0f)
        ).ToList();
        private static int Speed = 300;      // Speed of the Bolt (pixel/Second)
        private static int FrameSpeed = 25;  // Time between each frame of the Bolt animation (Frame/Second)
        public static int EnergyCost = 30;  // Energy consumed by shooting a Bolt (Jolts)
        public static float CooldownTime = 3f; // Time to wait before the next Bolt can be shot (Seconds)
        private const float _damage = 60;

        /// <summary>
        /// Sound played when this bullet is created.
        /// </summary>
        private static Sound sound = new Sound(Path.Combine("Weapons", "BoltSound.wav"));

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pY">Player Y coordinate on the BattleField Cell Grid.</param>
        public BoltBullet(Vector2 playerCoo, int pY, int blasterLevel) : base(playerCoo, blasterLevel, _damage, pY) { sound.Play(); }

        public override void Update()
        {
            CurrentFrame = (CurrentFrame + FrameSpeed * GameScene.dt) % Frames.Count;
            Coo.X += Speed* GameScene.dt;
        }

        protected override Texture2D GetImage()
        {
            return Frames[(int)CurrentFrame];
        }
    }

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
        private const float _damage = 1;

        /// <summary>
        /// Sound played when this bullet is created.
        /// </summary>
        private static Sound sound = new Sound(Path.Combine("Weapons", "ElectronSound.wav"));

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pY">Player Y coordinate on the BattleField Cell Grid.</param>
        public ElectronBullet(Vector2 playerCoo, int pY, int blasterLevel) : base(playerCoo, blasterLevel, _damage, pY) 
        {
            sound.Stop();
            sound.Play(); 
        }

        public override Rectangle GetHitbox()
        {
            // Example: adjust these values to match the sprite size
            return new Rectangle((int)Coo.X+10, (int)Coo.Y+10, 20, 20);
        }

        protected override Texture2D GetImage()
        {
            return Frames[(int)CurrentFrame];
        }

        public override void Update()
        {
            CurrentFrame = (CurrentFrame + FrameSpeed * GameScene.dt) % Frames.Count;
            Coo.X += Speed* GameScene.dt;
        }
    }

    public class QuantumBullet : BlasterBullet
    {
        public const string Name = "Quantum";
        private static string _framesPath = Path.Combine("Battle", "Weapons", "Blaster", "Quantum");
        protected new static readonly List<Texture2D> Frames = Enumerable.Range(0, 7).Select(
            i => GraphicManager.LoadImage(Path.Combine(_framesPath, $"{i}.png"), scale: 2.0f)
        ).ToList();
        private static int Speed = 300;      // Speed of the Bolt (pixel/Second)
        private static int FrameSpeed = 25;  // Time between each frame of the Bolt animation (Frame/Second)
        public static int EnergyCost = 30;  // Energy consumed by shooting a Bolt (Jolts)
        public static float CooldownTime = 3f; // Time to wait before the next Bolt can be shot (Seconds)
        private const float _damage = 100;  // Damage dealt every second the enemy is in contact with this Damager.

        /// <summary>
        /// Sound played when this bullet is created.
        /// </summary>
        private static Sound sound = new Sound(Path.Combine("Weapons", "QuantumSound.wav"));

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pY">Player Y coordinate on the BattleField Cell Grid.</param>
        public QuantumBullet(Vector2 playerCoo, int pY, int blasterLevel) : base(playerCoo, blasterLevel, _damage, pY)
        {
            DealsContinuousDamage = true;
            sound.Play();
        }

        public override void ApplyHitEffect()
        {
            
        }

        protected override Texture2D GetImage()
        {
            return Frames[(int)CurrentFrame];
        }

        public override void Update()
        {
            CurrentFrame += FrameSpeed * GameScene.dt;
            if (CurrentFrame < Frames.Count-1)
                Coo = new Vector2(Coo.X + Speed * GameScene.dt, Coo.Y);
            else if (Random.RandDouble() > 0.75f)
            {
                Coo.X += Speed * GameScene.dt;
                // Quantum bullet can switch between 4 rows where Y = 550, 450, 350, 250
                int randomRow = Random.RandInt(4);
                Coo.Y = randomRow * 150 + 440;
                CurrentFrame = 0;
            }
            else
                CurrentFrame = 0;
        }
    }
}