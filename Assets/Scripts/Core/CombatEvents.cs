using System;
using UnityEngine;

namespace NeonCaliber.Core
{
    /// <summary>
    /// Global combat event bus. Perks/synergies subscribe here instead of being checked inside weapons.
    /// Subscribe in OnEnable, unsubscribe in OnDisable. Cleared on domain reload / play start.
    /// </summary>
    public static class CombatEvents
    {
        /// <summary>(origin, direction) for every projectile fired by the player.</summary>
        public static event Action<Vector2, Vector2> ShotFired;
        /// <summary>(reload duration in seconds).</summary>
        public static event Action<float> ReloadStarted;
        public static event Action ReloadFinished;
        /// <summary>(position, xp value) when an enemy dies.</summary>
        public static event Action<Vector2, int> EnemyKilled;
        /// <summary>(center, radius) of any explosion.</summary>
        public static event Action<Vector2, float> Explosion;
        /// <summary>A player-owned projectile damaged something.</summary>
        public static event Action<Combat.ProjectileHit> PlayerProjectileHit;
        /// <summary>(origin) when an enemy fires a projectile.</summary>
        public static event Action<Vector2> EnemyProjectileFired;
        /// <summary>(position) when an enemy dies while burning.</summary>
        public static event Action<Vector2> BurningEnemyDied;

        public static void RaiseShotFired(Vector2 origin, Vector2 direction) => ShotFired?.Invoke(origin, direction);
        public static void RaiseReloadStarted(float duration) => ReloadStarted?.Invoke(duration);
        public static void RaiseReloadFinished() => ReloadFinished?.Invoke();
        public static void RaiseEnemyKilled(Vector2 position, int xpValue) => EnemyKilled?.Invoke(position, xpValue);
        public static void RaiseExplosion(Vector2 center, float radius) => Explosion?.Invoke(center, radius);
        public static void RaisePlayerProjectileHit(Combat.ProjectileHit hit) => PlayerProjectileHit?.Invoke(hit);
        public static void RaiseEnemyProjectileFired(Vector2 origin) => EnemyProjectileFired?.Invoke(origin);
        public static void RaiseBurningEnemyDied(Vector2 position) => BurningEnemyDied?.Invoke(position);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSubscribers()
        {
            ShotFired = null;
            ReloadStarted = null;
            ReloadFinished = null;
            EnemyKilled = null;
            Explosion = null;
            PlayerProjectileHit = null;
            EnemyProjectileFired = null;
            BurningEnemyDied = null;
        }
    }
}
