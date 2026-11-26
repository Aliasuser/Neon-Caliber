using NeonCaliber.Combat;
using NeonCaliber.Upgrades;
using UnityEngine;

namespace NeonCaliber.Player
{
    /// <summary>8-way movement; slowed by the equipped weapon while firing; scaled by MoveSpeed upgrades.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private CharacterData _character;
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private WeaponController _weapon;
        [Tooltip("Optional. Upgrade bonuses.")]
        [SerializeField] private PlayerStats _stats;

        private Rigidbody2D _body;

        private void Awake() => _body = GetComponent<Rigidbody2D>();

        private void FixedUpdate()
        {
            Vector2 move = Vector2.ClampMagnitude(_input.Move, 1f);
            float firing = _weapon != null ? _weapon.MoveSpeedMultiplier : 1f;
            float upgrades = _stats != null ? _stats.Multiplier(StatType.MoveSpeed) : 1f;
            _body.linearVelocity = move * (_character.MoveSpeed * firing * upgrades);
        }
    }
}
