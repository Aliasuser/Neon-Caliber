using NeonCaliber.Core;
using UnityEngine;

namespace NeonCaliber.Summons
{
    /// <summary>Synergy perk: every finished reload makes each drone fire a ring burst.</summary>
    public class DroneBarragePerk : MonoBehaviour
    {
        [SerializeField, Min(1)] private int _bulletsPerDrone = 6;

        private void OnEnable() => CombatEvents.ReloadFinished += Fire;
        private void OnDisable() => CombatEvents.ReloadFinished -= Fire;

        private void Fire()
        {
            // Reloads are rare (seconds apart), so a scene lookup here is cheap.
            foreach (var drone in FindObjectsByType<DroneSummon>())
                drone.FireBurst(_bulletsPerDrone);
        }
    }
}
