using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Threading.Tasks;
using Cyvatar.src.Utils;
using System.Diagnostics;
using Cyvatar.src.Battle.Fields;


namespace Cyvatar.src.GameScenes
{
    public class BattleScene : GameScene
    {
        public static SpriteFont HpFont;
        public static BattleField Field = new BattleField(typeof(RandomFieldGenerator));

        // Transition control
        private GameSceneLink _nextScene;

        // private readonly ContentManager _content;   // Optional if you use Content Pipeline

        public Controller Controller { get; set; } = new DualSenseController();

        public BattleScene(GraphicsDevice graphicsDevice) : base(graphicsDevice, GameSceneLink.LBattleScene, requiresLoading:true) { }

        public override void Load()
        {
            Field.Load();
            HpFont = GraphicManager.LoadFont("HPFont");
        }

        public override void Update()
        {
            // When this happens, there should be a "Are you sure you want to try quitting the battle?"
            var keyboard = Keyboard.GetState();
            if (keyboard.IsKeyDown(Keys.Escape))
            {
                _nextScene = GameSceneLink.LOpenWorld;  // Return to open world
                return;
            }

            Field.Update(Controller.GetPressed());
        }

        public override void Draw()
        {
            Field.Draw();
        }

        public override void SetNextScene()
        {
            base.SetNextScene();
            GameSceneLink next = _nextScene;
        }

        public override void Dispose()
        {
            Field?.Dispose();
        }
    }
}
