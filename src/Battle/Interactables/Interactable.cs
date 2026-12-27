using Cyvatar.src.Battle.Fields;
using Cyvatar.src.Battle.Warriors;
using Cyvatar.src.Utils.Animations;
using Cyvatar.src.Utils.Movement;
using Microsoft.Xna.Framework;
using System;


namespace Cyvatar.src.Battle.Interactables
{
    public enum InteractableState
    {
        Spawning,

        On,

        /// <summary>
        /// This State means the Interactable was destroyed and has no longer any effect on the Warriors.
        /// BUT it does not mean it has yet been removed from the battlefield.
        /// </summary>
        Off
    }

    public abstract class Interactable : IDisposable
    {
        /// <summary>
        /// Defines if the Interactable affects the Player (EnemyFire) or an Enemy (FriendlyFire).
        /// </summary>
        public OriginType Origin;

        #region Animations

        protected Animation SpawningAnimation;
        protected Animation OnAnimation;
        protected Animation OffAnimation;

        #endregion Animations

        #region State

        public InteractableState State
        {
            get
            {
                // If there is a spawning animation and it has not ended, the state is Spawning
                if (!SpawningAnimation?.HasEnded ?? false) return InteractableState.Spawning;
                
                // When the integrity of the interactable reaches 0, it means it was destroyed. 
                if (Integrity <= 0) return InteractableState.Off;

                return InteractableState.On;
            }
        }

        /// <summary>
        /// When Integrity reaches 0, it means the Interactable has been destroyed.
        /// </summary>
        protected float Integrity=1;

        /// <summary>
        /// If this Flag is set to true, the Interactable should be eliminated from the BattleField.
        /// In other words when ToBeDeleted = True it ceases to exist.
        /// </summary>
        public bool ToBeDeleted
        {
            get
            {
                // Out of bounds
                if (Coo.X > GameSceneManager.ScreenWidth+500 || Coo.X < -100)
                    return true;

                // Destroyed
                if (Integrity <= 0 && (OffAnimation?.HasEnded ?? true))
                    return true;

                return false;
            }
        }
        
        #endregion State

        #region Position and Movement

        /// <summary>
        /// Position in (pixelsX, pixelsY).
        /// </summary>
        public Vector2 Coo { get => Movement?.Coo ?? Vector2.Zero; }

        /// <summary>
        /// The depth of the Damager. Allows to know the order to display the Damager on the Field.
        /// </summary>
        public int Z
        {
            get => _z == 1000 ? BattleField.RowCount - Y : _z;
            set { _z = value; }
        }
        private int _z = 1000;

        public int Y { get; set; }


        /// <summary>
        /// Component of an Interactable responsible for its movement.
        /// </summary>
        public MovementManager Movement;

        #endregion Position and Movement

        public Interactable(OriginType origin, int y) { Origin = origin; Y = y; }

        public virtual void Destroy() { Integrity = 0; }

        public abstract Rectangle GetHitbox();

        /// <summary>
        /// Defines the behaviour of the Interactable when it hits something.
        /// Stuff that could be done: Destroy(); Animations; Sound Effects; ...
        /// </summary>
        public abstract void ApplyHitEffect(Warrior warrior);

        #region Update

        /// <summary>
        /// The behaviour of the interactable when it is in the SPAWNING State.
        /// </summary>
        protected virtual void SPAWNINGStateUpdate() { SpawningAnimation?.Update(); }

        /// <summary>
        /// The behaviour of the interactable when it is in the On State.
        /// </summary>
        protected abstract void ONStateUpdate();

        /// <summary>
        /// The behaviour of the interactable when it is in the OFF State.
        /// </summary>
        protected virtual void OFFStateUpdate() { }

        public void Update() 
        {
            switch (State)
            {
                case InteractableState.Spawning:
                    SPAWNINGStateUpdate();
                    break;
                case InteractableState.On:
                    ONStateUpdate();
                    break;
                case InteractableState.Off:
                    OFFStateUpdate();
                    break;
            }
        }

        #endregion Update

        #region Draw

        /// <summary>
        /// The behaviour of the interactable when it is in the On State.
        /// </summary>
        protected abstract void ONStateDraw();

        public void Draw()
        {
            switch (State)
            {
                case InteractableState.Spawning:
                    SpawningAnimation?.Draw();
                    break;
                case InteractableState.On:
                    ONStateDraw();
                    break;
                case InteractableState.Off:
                    OffAnimation?.Draw();
                    break;
            }
        }

        #endregion Draw

        public virtual void Dispose()
        {
            SpawningAnimation?.Dispose();
            OnAnimation?.Dispose();
            OffAnimation?.Dispose();
        }
    }
}