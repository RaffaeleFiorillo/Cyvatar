using Cyvatar.src.GameScenes;
using System.Threading;


namespace Cyvatar.src.Battle.Interactables
{
    public class Damage
    {
        /// <summary>
        /// Defines if the damager deals a continuous amount of damage instead of a one-hit damage.
        /// </summary>
        public bool DealsContinuousDamage = false;

        /// <summary>
        /// Base amount of damage dealt by this Damage.
        /// </summary>
        public float Value;

        public Damage(float value, bool dealsContinuousDamage = false)
        {
            Value = value;
            DealsContinuousDamage = dealsContinuousDamage;
        }

        public float CalculateDamage() { return DealsContinuousDamage ? Value*GameScene.dt : Value; }
    }
}
