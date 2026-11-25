using NeonCaliber.Combat;
using UnityEngine;

namespace NeonCaliber.Enemies
{
    /// <summary>Removes the enemy when its Health runs out. (Will release to a pool once spawning exists.)</summary>
    public class EnemyDeath : MonoBehaviour
    {
        [SerializeField] private Health _health;

        private void OnEnable() => _health.Died += OnDied;
        private void OnDisable() => _health.Died -= OnDied;

        private void OnDied() => gameObject.SetActive(false);
    }
}
