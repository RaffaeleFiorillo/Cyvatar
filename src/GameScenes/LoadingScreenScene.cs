using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Cyvatar.src.Utils;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace Cyvatar.src.GameScenes
{
    public class LoadingScreenScene : GameScene
    {
        #region Properties

        /// <summary>Minimum time (seconds) this scene stays visible per loading cycle.</summary>
        public const float MinimumSeconds = 1f;
        private float TimeToNextImage = 1.5f;
        private const int _imagesCount = 3;

        // Bar layout (pixels)
        private const int BarWidth = 600;
        private const int BarHeight = 24;

        private Texture2D _image;
        private Vector2 _imageCoo;

        private float _elapsedSeconds = 0;

        private Rectangle _loadingBarBorderRect;
        private Rectangle _loadingBarFillRect;

        #endregion Properties

        public LoadingScreenScene(GraphicsDevice graphicsDevice) : base(graphicsDevice, GameSceneLink.LoadingScreen)
        {
            SwitchImage();

            // Bar: border, dark background, then the fill
            int barX = 660;
            int barY = 900;

            _loadingBarBorderRect = new Rectangle(barX, barY, BarWidth, BarHeight);
            _loadingBarFillRect = new Rectangle(barX, barY, 1, BarHeight);
        }

        private void SwitchImage()
        {
            int imageName = Random.RandInt(_imagesCount);
            _image = GraphicManager.LoadImage(Path.Combine("Menu", "LoadingScreen", $"{imageName}.png"));
            _imageCoo = new Vector2((GameSceneManager.ScreenWidth - _image.Width)/2, 100);
        }

        public override void Update()
        {
            _elapsedSeconds += GameScene.dt;
            int newBarWidth = (int)(_elapsedSeconds / MinimumSeconds * BarWidth);
            _loadingBarFillRect.Width =  newBarWidth < BarWidth ? newBarWidth : BarWidth;

            TimeToNextImage -= GameScene.dt;
            if (TimeToNextImage <= 0)
            {
                TimeToNextImage = 1.5f;
                SwitchImage();
            }

            HasEnded = _elapsedSeconds >= MinimumSeconds;
        }

        public override void Draw()
        {
            GraphicManager.Screen.Draw(_image, _imageCoo, Color.White);
            GraphicManager.DrawRectangle(_loadingBarFillRect, Color.Purple);
            GraphicManager.DrawEmptyRectangle(_loadingBarBorderRect, 5, Color.White);  
        }

        public override void Load() { throw new System.Exception("Error: LoadingScreenScene.Load Cannot be used. Constructor should suffice."); }

        public override void Dispose()
        {
            _image?.Dispose();
        }
    }
}
