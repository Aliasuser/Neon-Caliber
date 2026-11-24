using NeonCaliber.Combat;
using UnityEngine;

namespace NeonCaliber.Player
{
    /// <summary>8-way movement; slowed by the equipped weapon while firing.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private CharacterData _character;
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private WeaponController _weapon;

        private Rigidbody2D _body;

        private void Awake() => _body = GetComponent<Rigidbody2D>();

        private void FixedUpdate()
        {
            Vector2 move = Vector2.ClampMagnitude(_input.Move, 1f);
            float multiplier = _weapon != null ? _weapon.MoveSpeedMultiplier : 1f;
            _body.linearVelocity = move * (_character.MoveSpeed * multiplier);
        }
    }
}
