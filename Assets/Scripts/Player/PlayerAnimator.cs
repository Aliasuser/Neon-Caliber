using UnityEngine;

namespace NeonCaliber.Player
{
    /// <summary>
    /// Picks Idle/Walk x Down/Side/Up from aim direction and velocity, and flips side frames.
    /// Animator states must be named Idle_D, Idle_S, Idle_U, Walk_D, Walk_S, Walk_U.
    /// </summary>
    public class PlayerAnimator : MonoBehaviour
    {
        private static readonly int[] IdleStates =
            { Animator.StringToHash("Idle_D"), Animator.StringToHash("Idle_S"), Animator.StringToHash("Idle_U") };
        private static readonly int[] WalkStates =
            { Animator.StringToHash("Walk_D"), Animator.StringToHash("Walk_S"), Animator.StringToHash("Walk_U") };

        private const int Down = 0, Side = 1, Up = 2;

        [SerializeField] private Animator _animator;
        [SerializeField] private SpriteRenderer _bodySprite;
        [SerializeField] private PlayerAim _aim;
        [SerializeField] private Rigidbody2D _body;
        [SerializeField, Min(0f)] private float _walkSpeedThreshold = 0.1f;
        [Tooltip("Enable if the side-facing frames are drawn facing right.")]
        [SerializeField] private bool _sideFramesFaceRight = true;

        private int _currentState;

        private void Update()
        {
            Vector2 aim = _aim.AimDirection;
            int facing = Mathf.Abs(aim.x) >= Mathf.Abs(aim.y) ? Side : (aim.y > 0f ? Up : Down);
            bool walking = _body.linearVelocity.sqrMagnitude > _walkSpeedThreshold * _walkSpeedThreshold;

            int state = walking ? WalkStates[facing] : IdleStates[facing];
            if (state != _currentState)
            {
                _animator.Play(state);
                _currentState = state;
            }

            _bodySprite.flipX = facing == Side && (aim.x < 0f) == _sideFramesFaceRight;
        }
    }
}
