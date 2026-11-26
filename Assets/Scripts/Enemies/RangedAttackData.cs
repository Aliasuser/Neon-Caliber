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
        [Tooltip("Seconds the aim line shows before firing. Aim is locked when it appears.")]
        [Min(0f)] public float TelegraphTime = 0.6f;
        [Min(0.1f)] public float ProjectileSpeed = 7f;
        [Min(0.1f)] public float ProjectileLifetime = 2.5f;
        [Min(0f)] public float Damage = 1f;
    }
}
