using UnityEngine;

namespace NeonCaliber.Combat
{
    [CreateAssetMenu(menuName = "Neon Caliber/Weapon Data", fileName = "WeaponData")]
    public class WeaponData : ScriptableObject
    {
        public enum ReloadStyle { Magazine, PerRound }

        [Header("Visual")]
        public Sprite GunSprite;
        [Tooltip("Tick if the gun art points left; it is mirrored so the barrel points along the aim.")]
        public bool GunSpriteFacesLeft;
        [Min(0.1f)] public float GunScale = 1f;
        [Tooltip("Gun sprite position on the weapon pivot.")]
        public Vector2 GunOffset = new Vector2(0.35f, 0f);
        [Tooltip("Where projectiles spawn, on the weapon pivot.")]
        public Vector2 MuzzleOffset = new Vector2(0.6f, 0f);
        public Sprite MuzzleFlashSprite;
        [Min(0f)] public float MuzzleFlashDuration = 0.05f;
        [Min(0.01f)] public float MuzzleFlashScale = 1f;
        [Tooltip("Optional. Played per shot instead of the default player shot sound.")]
        public NeonCaliber.Core.SoundEffect FireSound;

        [Header("Firing")]
        [Tooltip("Hold to keep firing; off = one shot per press.")]
        public bool Automatic = true;
        [Tooltip("Projectiles added by each +1 Projectile Count upgrade.")]
        [Min(1)] public int PelletsPerProjectileBonus = 1;
        [Tooltip("Total fan width cap in degrees (360 = no cap).")]
        [Range(0f, 360f)] public float MaxFanDegrees = 360f;
        [Tooltip("Random +/- fraction applied to each projectile's speed.")]
        [Range(0f, 0.5f)] public float SpeedJitter = 0f;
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
        public ReloadStyle Reload = ReloadStyle.Magazine;
        [Tooltip("PerRound only: extra seconds per missing round.")]
        [Min(0f)] public float PerRoundTime = 0.35f;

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
