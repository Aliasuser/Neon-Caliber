using NeonCaliber.Combat;
using UnityEngine;

namespace NeonCaliber.Enemies
{
    /// <summary>Test target: hides on death, then refills and reappears after a delay.</summary>
    public class TrainingDummy : MonoBehaviour
    {
        [SerializeField] private Health _health;
        [Tooltip("Visual + collider objects hidden while 'dead'.")]
        [SerializeField] private GameObject _body;
        [SerializeField] private Collider2D _collider;
        [SerializeField, Min(0f)] private float _respawnDelay = 1f;

        private float _respawnTime = -1f;

        private void OnEnable() => _health.Died += OnDied;
        private void OnDisable() => _health.Died -= OnDied;

        private void OnDied()
        {
            _body.SetActive(false);
            _collider.enabled = false;
            _respawnTime = Time.time + _respawnDelay;
        }

        private void Update()
        {
            if (_respawnTime < 0f || Time.time < _respawnTime) return;

            _respawnTime = -1f;
            _health.ResetHealth();
            _body.SetActive(true);
            _collider.enabled = true;
        }
    }
}
