using Cyvatar.src.GameScenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Diagnostics;
using System.IO;


namespace Cyvatar.src.Battle.Interactables.Damagers
{
    public abstract class Damager : Interactable
    {
        #region Properties

        /// <summary>
        /// Base folder where the Interactable' images can be found.
        /// </summary>
        protected readonly string _baseImagePath = Path.Combine("Battle", "Weapons");

        /// <summary>
        /// Defines if the damager deals a continuous amount of damage instead of a one-hit damage.
        /// </summary>
        public bool DealsContinuousDamage = false;

        /// <summary>
        /// Amount of damage dealt by this Damager.
        /// </summary>
        public float Damage;

        #endregion Properties

        protected Damager(OriginType origin, float damage, int y) : base(origin, y)
        { 
            Damage = damage;
        }

        #region Methods

        /// <summary>
        /// The logic of which image the Damager has curerntly, is implemented by the Damager itself.
        /// </summary>
        /// <returns>The current image of the Damager</returns>
        protected abstract Texture2D GetImage();

        /// <summary>
        /// Returns the hitbox of this Damager.
        /// </summary>
        public abstract Rectangle GetHitbox();

        /// <summary>
        /// Defines the behaviour of the Damager when it hits something.
        /// As the Base Behaviour, The Damager's Integrity decreases of 1 unit.
        /// Since the default Integrity is 1, the Damager is usually Deleted after 1 Hit.
        /// Ex: Animations, Sound Effects, ToBeDeleted, ...
        /// </summary>
        public virtual void ApplyHitEffect() { Integrity -= 1; }

        public virtual void Destroy() { Integrity = 0; }

        #endregion Methods
    }


    public class HitValue
    {
        #region Properties

        private static readonly SpriteFont Font = GraphicManager.LoadFont("HitFont");

        private readonly Rectangle _rectangle;

        public Color Color { get => _color*Solidity; set { _color = value; } }
        private Color _color = Color.Yellow;

        /// <summary>
        /// Hit's Numeric Damage Value displayed on the screen.
        /// </summary>
        private float Value;

        /// <summary>
        /// Current level of solidity the text has (1: fully visible; 0: transparent;)
        /// </summary>
        public float Solidity = 1;

        /// <summary>
        /// Speed in %/Second the text fades;
        /// value of 1: 100%/second
        /// value of 0.5 50%/second
        /// </summary>
        private float FadingSpeed;

        #endregion Propeerties

        public HitValue(float value, Vector2 location,  float fadingSpeed=1)
        {
            Value = value;
            FadingSpeed = fadingSpeed;
            _rectangle = new Rectangle((int)location.X, (int)location.Y, value.ToString().Length*20, 20);
        }

        public void Update()
        {
            Solidity -= FadingSpeed * GameScene.dt;
        }

        public void Draw()
        {
            GraphicManager.DrawCenteredText(Value.ToString(), Font, _rectangle, Color, scale:1.5f);
        }
    }
}