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

        public static void RaiseShotFired(Vector2 origin, Vector2 direction) => ShotFired?.Invoke(origin, direction);
        public static void RaiseReloadStarted(float duration) => ReloadStarted?.Invoke(duration);
        public static void RaiseReloadFinished() => ReloadFinished?.Invoke();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSubscribers()
        {
            ShotFired = null;
            ReloadStarted = null;
            ReloadFinished = null;
        }
    }
}
