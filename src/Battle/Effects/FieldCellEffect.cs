using Cyvatar.src.GameScenes;
using Cyvatar.src.Utils.Animations;
using Cyvatar.src.Battle.Warriors;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http.Headers;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace Cyvatar.src.Battle.Effects
{
    public enum CellEffectState
    {
        /// <summary>
        /// The CreationAnimation is still being displayed.
        /// </summary>
        Creation,

        /// <summary>
        /// The CreationAnimation is still being displayed, but now the EffectAnimation is displayed under (simulating the transition). 
        ///  The Effect is not Active yet. 
        /// </summary>
        Activation,

        /// <summary>
        /// The Effect of the cell affects the Warriors that step on the Cell containing it.
        /// </summary>
        Active,

        /// <summary>
        /// The Effect has reached the end of its occurrence and no longer serves a purpose. It will be removed from the Field.
        /// </summary>
        Dead
    }

    public abstract class FieldCellEffect : IDisposable
    {
        #region Properties

        public int X;
        public int Y;

        /// <summary>
        /// This is a unique way to identify the Effect (inside the BattleField.FieldEffects List).
        /// </summary>
        public Guid ID { get; private set; } = Guid.NewGuid();

        protected Vector2 Coo;

        protected FrameAnimation CreationAnimation;
        protected FrameAnimation FadeOutAnimation;
        protected FrameAnimation EffectAnimation;

        public CellEffectState State { get => HasEnded ? CellEffectState.Dead : _state; set { _state = value; } }
        private CellEffectState _state = CellEffectState.Creation;

        /// <summary>
        /// Amount of seconds the Effect stays on the Cell before being removed.
        /// To make an Effect last until X happens, the Update method should include a mechanism to increase the LifeTime so that it never reaches 0;
        /// </summary>
        protected float LifeTime;

        /// <summary>
        /// When this Flag is set to true, the Effect is removed from the BattleField.
        /// </summary>
        public bool HasEnded { get => ForceDelete || FadeOutAnimation.HasEnded; }

        /// <summary>
        /// Flag used to force the removal of the Effect from the Battle Field.
        /// </summary>
        public bool ForceDelete = false;

        /// <summary>
        /// When the CreationAnimation reaches this frame, the Effect enters the Activation State.
        /// </summary>
        protected int ActivationFrame;

        #endregion Properties

        public FieldCellEffect(int x, int y, int activationFrame, float lifeTime=6)
        {
            X = x;
            Y = y;
            Coo = new Vector2(20+x*189, y*-143+872);
            ActivationFrame = activationFrame;
            LifeTime = lifeTime;
        }


        public abstract void ApplyEffect(Warrior warrior);

        public virtual void Update()
        {
            if (HasEnded)
            {
                BattleField.RemoveFromCell(this);
                return;
            }

            if (CreationAnimation.CurrentFrame < ActivationFrame)
            {
                State = CellEffectState.Creation;
                CreationAnimation.Update();
            }
            else if (CreationAnimation.CurrentFrame >= ActivationFrame && !CreationAnimation.HasEnded)
            {
                State = CellEffectState.Activation;
                CreationAnimation.Update();
                EffectAnimation.Update();
            }
            else if(LifeTime > 0)
            {
                State = CellEffectState.Active;
                EffectAnimation.Update();
                LifeTime -= GameScene.dt;
            }
            else if (LifeTime <= 0)
            {
                State = CellEffectState.Dead;
                FadeOutAnimation.Update();
            }
        }

        public void Draw()
        {
            switch (State)
            {
                case CellEffectState.Creation:
                    CreationAnimation.Draw();
                    break;
                case CellEffectState.Activation:
                    EffectAnimation.Draw();
                    CreationAnimation.Draw();
                    break;
                case CellEffectState.Active:
                    EffectAnimation.Draw();
                    break;
                case CellEffectState.Dead:
                    FadeOutAnimation.Draw();
                    break;
            }
        }

        public void Dispose()
        {
            CreationAnimation?.Dispose();
            EffectAnimation?.Dispose();
            FadeOutAnimation?.Dispose();
            ForceDelete = true;  // Important since the Effect must be removed from the Battle Field Active Effects (BattleField.FieldEffects)
        }
    }
}