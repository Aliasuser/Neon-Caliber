using NeonCaliber.Combat;
using UnityEngine;

namespace NeonCaliber.Enemies
{
    /// <summary>Walks straight at the target. Applies EnemyData speed and health on enable.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyChaser : MonoBehaviour
    {
        private const string PlayerTag = "Player";

        [SerializeField] private EnemyData _data;
        [SerializeField] private Health _health;
        [Tooltip("Optional. Falls back to the object tagged Player.")]
        [SerializeField] private Transform _target;

        private Rigidbody2D _body;

        public Vector2 Velocity => _body.linearVelocity;
        public Transform Target => _target;
        /// <summary>When true the enemy stands still (e.g. while a fuse burns). Reset on enable.</summary>
        public bool Halted { get; set; }

        private void Awake() => _body = GetComponent<Rigidbody2D>();

        private void OnEnable()
        {
            Halted = false;
            _health.Initialize(_data.MaxHealth);
            if (_target == null)
            {
                var player = GameObject.FindWithTag(PlayerTag);
                if (player != null) _target = player.transform;
            }
        }

        /// <summary>Used by spawners to assign the target directly.</summary>
        public void SetTarget(Transform target) => _target = target;

        private void FixedUpdate()
        {
            if (_target == null || _health.IsDead || Halted)
            {
                _body.linearVelocity = Vector2.zero;
                return;
            }

            Vector2 toTarget = (Vector2)_target.position - _body.position;
            _body.linearVelocity = toTarget.sqrMagnitude > 0.01f ? toTarget.normalized * _data.MoveSpeed : Vector2.zero;
        }
    }
}
