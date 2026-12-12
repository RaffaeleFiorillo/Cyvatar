using Cyvatar.src.GameScenes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Diagnostics;
using System.IO;


namespace Cyvatar.src.Battle.Weapons
{
    /// <summary>
    /// Informs to which side of the Warriors the Damager serves its purpose.
    /// </summary>
    public enum OriginType
    {
        /// <summary>
        /// When a Damager was originated by the player or has been converted to be on the player's side.
        /// This means that this type of Damager only affects an Enemy.
        /// </summary>
        FriendlyFire,

        /// <summary>
        /// When a Damager was originated by an Enemy or has been converted to the enemy's side.
        /// This means that this type of Damager only affects an player.
        /// </summary>
        EnemyFire
    }

    public abstract class Damager : IDisposable
    {
        #region Properties

        /// <summary>
        /// Position in (pixelsX, pixelsY).
        /// </summary>
        public Vector2 Coo;

        /// <summary>
        /// The depth of the Damager. Allows to know the order to display the Damager on the Field.
        /// </summary>
        public int Z;

        /// <summary>
        /// Base folder where the Damagers' images can be found.
        /// </summary>
        protected readonly string _baseImagePath = Path.Combine("Battle", "Weapons");

        /// <summary>
        /// Defines if the Damager damages the Player (EnemyFire) or an Enemy (FriendlyFire).
        /// </summary>
        public OriginType Type;

        /// <summary>
        /// When Integrity reaches 0, it means the Damager has been destroyed.
        /// </summary>
        protected float Integrity=1; 

        /// <summary>
        /// If this Flag is set to true, the Damager should be eliminated from the BattleField.Damagers list.
        /// In other words when ToBeDeleted = True it ceases to exist.
        /// </summary>
        public bool ToBeDeleted {
            get
            {
                if (Coo.X > GameSceneManager.ScreenWidth || Coo.X < -100)
                    return true;

                if (Coo.Y > GameSceneManager.ScreenHeight)
                    return true;

                if (Integrity <= 0)
                    return true;

                return false;
            }
        }

        /// <summary>
        /// Defines if the damager deals a continuous amount of damage instead of a one-hit damage.
        /// </summary>
        public bool DealsContinuousDamage = false;

        /// <summary>
        /// Amount of damage dealt by this Damager.
        /// </summary>
        public float Damage;

        #endregion Properties

        protected Damager(OriginType type, float damage, int z) { Type = type; Damage = damage; Z = z; }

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

        public abstract void Update();

        public abstract void Draw();

        public abstract void Dispose();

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
