namespace Cyvatar.src.Battle.Interactables
{
    /// <summary>
    /// Informs to which side of the Warriors the Damager serves its purpose.
    /// </summary>
    public enum OriginType
    {
        /// <summary>
        /// When an Interactable was originated by the player or has been converted to be on the player's side.
        /// This means that this type of Interactable only affects an Enemy.
        /// </summary>
        FriendlyFire,

        /// <summary>
        /// When a Interactable was originated by an Enemy or has been converted to the enemy's side.
        /// This means that this type of Interactable only affects an player.
        /// </summary>
        EnemyFire
    }
}
