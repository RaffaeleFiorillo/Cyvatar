using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Cyvatar.src.GameScenes
{
    public class LoadingScreenScene : GameScene
    {
        #region Properties

        /// <summary>Minimum time (seconds) this scene stays visible per loading cycle.</summary>
        public const float MinimumSeconds = 3.0f;

        // Bar layout (pixels)
        private const int BarWidth = 600;
        private const int BarHeight = 24;

        private Texture2D _image;
        private Vector2 _imageCoo = new Vector2((GameSceneManager.ScreenWidth-BarWidth)/6, 50);

        private float _elapsedSeconds = 0;

        private Rectangle _loadingBarBorderRect;
        private Rectangle _loadingBarFillRect;

        #endregion Properties

        public LoadingScreenScene(GraphicsDevice graphicsDevice) : base(graphicsDevice, GameSceneLink.LoadingScreen)
        {
            // Runs synchronously on the main thread (see GameSceneManager.Initialize()).
            _image = GameSceneManager.LoadImage(Path.Combine("Architecture", "BattleField Architecture.png"));

            // Bar: border, dark background, then the fill
            int barX = 660;
            int barY = 900;

            _loadingBarBorderRect = new Rectangle(barX, barY, BarWidth, BarHeight);
            _loadingBarFillRect = new Rectangle(barX, barY, 1, BarHeight);
        }

        public override void Update()
        {
            _elapsedSeconds += GameScene.dt;
            _loadingBarFillRect.Width =  (int)(_elapsedSeconds/MinimumSeconds * BarWidth);
            HasEnded = _elapsedSeconds >= MinimumSeconds;
        }

        public override void Draw()
        {
            GraphicManager.Screen.Draw(_image, _imageCoo, Color.White);
            GraphicManager.DrawRectangle(_loadingBarFillRect, Color.Purple);
            GraphicManager.DrawEmptyRectangle(_loadingBarBorderRect, 5, Color.White);  
        }

        public override void Load() { throw new Exception("Error: LoadingScreenScene.Load Cannot be used. Constructor should suffice."); }
    }
}
