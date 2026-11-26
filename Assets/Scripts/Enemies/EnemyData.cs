using UnityEngine;

namespace NeonCaliber.Enemies
{
    [CreateAssetMenu(menuName = "Neon Caliber/Enemy Data", fileName = "EnemyData")]
    public class EnemyData : ScriptableObject
    {
        [Tooltip("World units per second.")]
        [Min(0f)] public float MoveSpeed = 2.2f;
        [Min(1f)] public float MaxHealth = 20f;
        [Tooltip("0 = run into the player. Otherwise hold this distance, backing off if the player gets much closer.")]
        [Min(0f)] public float PreferredDistance = 0f;
        [Tooltip("Damage dealt to the player on touch.")]
        [Min(0f)] public float ContactDamage = 1f;
        [Tooltip("XP carried by the gem this enemy drops.")]
        [Min(0)] public int XpValue = 1;
    }
}
