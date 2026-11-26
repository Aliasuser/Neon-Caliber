using NeonCaliber.Combat;
using UnityEngine;

namespace NeonCaliber.Enemies
{
    [CreateAssetMenu(menuName = "Neon Caliber/Ranged Attack Data", fileName = "RangedAttackData")]
    public class RangedAttackData : ScriptableObject
    {
        public Projectile ProjectilePrefab;
        [Tooltip("Starts an attack when the player is this close.")]
        [Min(0.5f)] public float Range = 7f;
        [Min(0.1f)] public float Cooldown = 2.5f;
        [Tooltip("Seconds it stands still before firing. Aims at the player when it fires.")]
        [UnityEngine.Serialization.FormerlySerializedAs("TelegraphTime")]
        [Min(0f)] public float WindUpTime = 0.35f;
        [Min(0.1f)] public float ProjectileSpeed = 7f;
        [Min(0.1f)] public float ProjectileLifetime = 2.5f;
        [Min(0f)] public float Damage = 1f;
    }
}
