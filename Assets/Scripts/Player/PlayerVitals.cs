using NeonCaliber.Combat;
using NeonCaliber.Upgrades;
using UnityEngine;

namespace NeonCaliber.Player
{
    /// <summary>Sets player max health from CharacterData, applies max-heart upgrades, and turns off control on death.</summary>
    public class PlayerVitals : MonoBehaviour
    {
        [SerializeField] private CharacterData _character;
        [SerializeField] private Health _health;
        [Tooltip("Optional. Max-health upgrades.")]
        [SerializeField] private PlayerStats _stats;
        [Tooltip("Components disabled when the player dies (input, movement, aim, weapon, animator).")]
        [SerializeField] private Behaviour[] _disableOnDeath;
        [SerializeField] private Rigidbody2D _body;

        private void Awake() => _health.Initialize(_character.MaxHealth);

        private void OnEnable()
        {
            _health.Died += OnDied;
            if (_stats != null) _stats.Changed += OnStatChanged;
        }

        private void OnDisable()
        {
            _health.Died -= OnDied;
            if (_stats != null) _stats.Changed -= OnStatChanged;
        }

        private void OnStatChanged(StatType stat, float amount)
        {
            if (stat == StatType.MaxHealth) _health.IncreaseMax(amount);
        }

        private void OnDied()
        {
            foreach (var behaviour in _disableOnDeath)
                if (behaviour != null) behaviour.enabled = false;
            _body.linearVelocity = Vector2.zero;
        }
    }
}
