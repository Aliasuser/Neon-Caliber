using NeonCaliber.Combat;
using UnityEngine;

namespace NeonCaliber.Player
{
    /// <summary>Sets player max health from CharacterData and turns off control on death.</summary>
    public class PlayerVitals : MonoBehaviour
    {
        [SerializeField] private CharacterData _character;
        [SerializeField] private Health _health;
        [Tooltip("Components disabled when the player dies (input, movement, aim, weapon, animator).")]
        [SerializeField] private Behaviour[] _disableOnDeath;
        [SerializeField] private Rigidbody2D _body;

        private void Awake() => _health.Initialize(_character.MaxHealth);

        private void OnEnable() => _health.Died += OnDied;
        private void OnDisable() => _health.Died -= OnDied;

        private void OnDied()
        {
            foreach (var behaviour in _disableOnDeath)
                if (behaviour != null) behaviour.enabled = false;
            _body.linearVelocity = Vector2.zero;
        }
    }
}
