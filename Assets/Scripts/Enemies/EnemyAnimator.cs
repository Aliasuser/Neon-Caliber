using UnityEngine;

namespace NeonCaliber.Enemies
{
    /// <summary>
    /// Plays Walk_D / Walk_S / Walk_U from movement direction and flips side frames.
    /// Keeps the last facing when standing still.
    /// </summary>
    public class EnemyAnimator : MonoBehaviour
    {
        private static readonly int[] WalkStates =
            { Animator.StringToHash("Walk_D"), Animator.StringToHash("Walk_S"), Animator.StringToHash("Walk_U") };

        private const int Down = 0, Side = 1, Up = 2;

        [SerializeField] private EnemyChaser _chaser;
        [SerializeField] private Animator _animator;
        [SerializeField] private SpriteRenderer _bodySprite;
        [Tooltip("Enable if the side-facing frames are drawn facing right.")]
        [SerializeField] private bool _sideFramesFaceRight;

        private int _currentState;

        private void OnEnable() => _currentState = 0;

        private void Update()
        {
            Vector2 velocity = _chaser.Velocity;
            if (velocity.sqrMagnitude < 0.01f) return;

            int facing = Mathf.Abs(velocity.x) >= Mathf.Abs(velocity.y) ? Side : (velocity.y > 0f ? Up : Down);
            int state = WalkStates[facing];
            if (state != _currentState)
            {
                _animator.Play(state);
                _currentState = state;
            }

            _bodySprite.flipX = facing == Side && (velocity.x < 0f) == _sideFramesFaceRight;
        }
    }
}
