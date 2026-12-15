using Cyvatar.src.GameScenes;
using Microsoft.Xna.Framework;


namespace Cyvatar.src.Utils.Movement
{
    internal class LinearMovementManager : MovementManager
    {
        public LinearMovementManager(Vector2 coo, float horizontalSpeed) : base(coo, new Vector2 (horizontalSpeed, 0))
        {
        }

        public override void Update()
        {
            Coo.X -= Speed.X * GameScene.dt;
        }
    }
}
