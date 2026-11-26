using UnityEngine;

namespace NeonCaliber.Combat
{
    [CreateAssetMenu(menuName = "Neon Caliber/Weapon Data", fileName = "WeaponData")]
    public class WeaponData : ScriptableObject
    {
        [Header("Firing")]
        [Tooltip("Shots per second while Fire is held.")]
        [Min(0.1f)] public float FireRate = 4f;
        [Min(1)] public int ProjectilesPerShot = 1;
        [Tooltip("Random spread, total cone in degrees.")]
        [Range(0f, 90f)] public float SpreadDegrees = 3f;
        [Tooltip("Degrees between bullets when several are fired per shot (fan).")]
        [Range(0f, 45f)] public float FanAngleStep = 12f;

        [Header("Magazine")]
        [Min(1)] public int MagazineSize = 6;
        [Min(0f)] public float ReloadTime = 1.1f;

        [Header("Projectile")]
        public Projectile ProjectilePrefab;
        [Min(0f)] public float Damage = 10f;
        [Min(0f)] public float ProjectileSpeed = 16f;
        [Min(0.05f)] public float ProjectileLifetime = 1.2f;

        [Header("Movement While Firing")]
        [Tooltip("Move speed multiplier while firing (1 = no slowdown).")]
        [Range(0.1f, 1f)] public float FiringMoveSpeedMultiplier = 0.7f;
        [Tooltip("Seconds the slowdown lingers after the last shot.")]
        [Min(0f)] public float FiringSlowdownLinger = 0.2f;
    }
}
