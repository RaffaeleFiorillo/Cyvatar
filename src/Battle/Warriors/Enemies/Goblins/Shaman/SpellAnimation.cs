using Cyvatar.src.GameScenes;
using Cyvatar.src.Utils.Animations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.IO;


namespace Cyvatar.src.Battle.Warriors.Enemies.Goblins.Shaman
{
    public class SpellAnimation : Animation
    {
        public enum AnimationState
        {
            Charging,
            Launching
        }

        private Vector2 Coo { get => InvokingAnimation.Coo; }
        public Vector2 FireBombCoo { get => FireBombCreation.Center + new Vector2(0, -30); }
        public AnimationState State = AnimationState.Charging;
        private SpellCastingAnimation InvokingAnimation;
        private FireBombCreationAnimation FireBombCreation;
        private Texture2D LaunchImage;

        private const float TimeInLaunchState = 1;
        private float TimeLeftInLaunchState = TimeInLaunchState;


        public SpellAnimation(Vector2 goblinPosition, float imageScale)
        {
            InvokingAnimation = new SpellCastingAnimation(goblinPosition, imageScale);
            LaunchImage = GraphicManager.LoadImage(Path.Combine("Battle", "Characters", "Enemies", "ShamanGoblin", "Launch.png"), scale: imageScale);

            FireBombCreation = new FireBombCreationAnimation(GetFireBombCoordinates());
        }

        public override void Reset()
        {
            InvokingAnimation.Reset();
            HasEnded = false;
            State = AnimationState.Charging;
            FireBombCreation = new FireBombCreationAnimation(GetFireBombCoordinates());

            TimeLeftInLaunchState = TimeInLaunchState;
        }

        public override void UpdateCoordinates(Vector2 goblinPosition)
        {
            InvokingAnimation.UpdateCoordinates(goblinPosition);
            FireBombCreation = new FireBombCreationAnimation(GetFireBombCoordinates());
        }

        private Vector2 GetFireBombCoordinates()
        {
            return new Vector2(Coo.X, Coo.Y + 100);
        }

        public override void Update()
        {
            switch (State)
            {
                case AnimationState.Charging:
                    InvokingAnimation.Update();
                    if (InvokingAnimation.HasEnded) InvokingAnimation.Reset();
                    FireBombCreation.Update();

                    if (FireBombCreation.HasEnded) State = AnimationState.Launching;
                    break;

                case AnimationState.Launching:
                    TimeLeftInLaunchState -= GameScene.dt;
                    HasEnded = TimeLeftInLaunchState <= 0;
                    break;
            }
        }

        public override void Draw()
        {
            switch (State)
            {
                case AnimationState.Charging:
                    InvokingAnimation.Draw();
                    FireBombCreation.Draw();
                    break;

                case AnimationState.Launching:
                    GraphicManager.Screen.Draw(LaunchImage, Coo, Color.White);
                    break;
            }
        }

        public override void Dispose()
        {
            InvokingAnimation?.Dispose();
            FireBombCreation?.Dispose();
            LaunchImage?.Dispose();
        }

    }
}
