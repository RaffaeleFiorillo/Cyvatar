using Cyvatar.src.GameScenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Cyvatar.src
{
    /// <summary>
    /// This Class is the main core of the Game architecture. It implements the logic that allows switching between GameScenes.
    /// </summary>
    public class GameSceneManager : Game
    {
        #region Properties

        /// <summary>
        /// This game uses the MonoGame framework and builds upon it. This property brings some graphic related functionalities from that foundation.
        /// </summary>
        private GraphicsDeviceManager _graphics;

        /// <summary>
        /// This game uses the MonoGame framework and builds upon it. This property brings some rendering related functionalities from that foundation.
        /// </summary>
        public static GraphicsDevice GameGraphicsDevice;

        /// <summary>
        /// A way to obtain the GameScene by knowing the corresponding GameSceneLink.
        /// </summary>
        private Dictionary<GameSceneLink, GameScene> _gameScenes = new();

        /// <summary>
        /// When a GameScene has ended, this class uses the link contained by this property to know to which GameScene it should go next.
        /// </summary>
        public static GameSceneLink NextGameScene = GameSceneLink.LBattleScene;

        /// <summary>
        /// The current GameScene being exposed to the player.
        /// </summary>
        private GameScene _currentGameScene;

        /// <summary>
        /// The GameSceneManager acts as a StateMachine, treating the CurrentGameScene according to the state it is in.
        /// </summary>
        private GameSceneState CurrentGameSceneState;

        /// <summary>
        /// Total Width of the Screen (Pixels).
        /// </summary>
        public const int ScreenWidth = 1920;

        /// <summary>
        /// Total Height of the Screen (Pixels).
        /// </summary>
        public const int ScreenHeight = 1080;

        /// <summary>
        /// Amount of frames being displayed every second.
        /// </summary>
        public const float FPS = 60f;

        #endregion Properties

        public GameSceneManager()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = false;

            GraphicManager.Content = Content;

            // Window setup (size, title, fps...) goes here
            Window.Title = "Cyvatar - Beta";
            _graphics.PreferredBackBufferWidth = ScreenWidth;
            _graphics.PreferredBackBufferHeight = ScreenHeight;
            IsFixedTimeStep = true;
            TargetElapsedTime = TimeSpan.FromSeconds(1.0 / FPS);
            _graphics.ApplyChanges();
        }

        /// <summary>
        /// This is the Method that is called the first time the Game is executed.
        /// </summary>
        protected override void Initialize()
        {
            GameGraphicsDevice = GraphicsDevice;
            // Register all interfaces
            RegisterGameScene(new BattleScene(GraphicsDevice));
            _currentGameScene = _gameScenes[NextGameScene];
            CurrentGameSceneState = GameSceneState.Loading;

            GraphicManager.Screen = new SpriteBatch(GraphicsDevice);

            base.Initialize();
        }

        private void RegisterGameScene(GameScene gameInterface)
        {
            if (_gameScenes.ContainsKey(gameInterface.Link))
                throw new Exception($"Duplicated interface link: {gameInterface.Link}");

            _gameScenes[gameInterface.Link] = gameInterface;
        }

        protected override void Update(GameTime gameTime)
        {
            switch (CurrentGameSceneState)
            {
                case GameSceneState.Unloaded:
                    _currentGameScene.LoadContent();
                    CurrentGameSceneState = GameSceneState.Loading;
                    break;

                case GameSceneState.Loading:
                    // LoadingGameScene.Update();

                    if (true) // CurrentGameScene.HasBeenLoaded
                        CurrentGameSceneState = GameSceneState.Running;
                    break;

                case GameSceneState.Running:
                    // The Scene does its thing.
                    _currentGameScene.Update(gameTime);

                    // Check if the current Scene has ended. If so, switch State
                    if (_currentGameScene.HasEnded)
                        CurrentGameSceneState = GameSceneState.Ended;
                    break;

                case GameSceneState.Ended:
                    // LoadingGameScene.Update();

                    if (!_gameScenes.ContainsKey(NextGameScene))
                        throw new Exception($"GameScene not found: {NextGameScene.ToString()}");

                    _currentGameScene = _gameScenes[NextGameScene];
                    CurrentGameSceneState = GameSceneState.Unloaded;
                    break;
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            GraphicManager.Screen.Begin();

            switch (CurrentGameSceneState)
            {
                case GameSceneState.Unloaded:
                    // LoadingGameScene.Draw();
                    break;

                case GameSceneState.Loading:
                    // LoadingGameScene.Draw();
                    break;

                case GameSceneState.Running:
                    _currentGameScene.Draw();
                    break;

                case GameSceneState.Ended:
                    // LoadingGameScene.Draw();
                    break;
            }
            GraphicManager.Screen.End();

            base.Draw(gameTime);
        }

        /// <summary>
        /// Called by Scenes to load images.
        /// </summary>
        /// <param name="path">Relative Path to the Image. It automatically starts the Path from the Content/Image/ directory.</param>
        /// <param name="size">The required Width and Height of the Image. When given, the image is rescaled to have this size.</param>
        /// <param name="scale">When given, the image is scaled up to this percentage size. 1.0 = 100%; 0.5 = 50%; etc.</param>
        /// <returns>The Loaded image.</returns>
        public static Texture2D LoadImage(string path, Vector2? size = null, float scale = 1.0f)
        {
            return GraphicManager.LoadImage(GameGraphicsDevice, path, size, scale);
        }
    }


    internal enum GameSceneState
    {
        Unloaded,
        Loading,
        Running,
        Ended
    }
}
/// <summary>
/// GameSceneManager.Update()
/// GameSceneState == Loading:
///    If when finished counting the scene is ready: GameSceneState = Running;
/// Else: Continue Loading and When finished: GameSceneState = Running;
/// LoadingScene.Update();
/// LoadingScene.Draw();
/// GameSceneState == Running:
/// GameScene.Update();
/// GameScene.Draw();
/// GameSceneState == Ended:
///    Prepare to Switch to CurrentGameScene.NextScene;
/// SaveGameSession();
/// GameSceneState = Loading;
/// </summary>