using NeonCaliber.Combat;
using UnityEngine;

namespace NeonCaliber.Enemies
{
    /// <summary>Walks straight at the target. Applies EnemyData speed and health on enable.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyChaser : MonoBehaviour
    {
        private const string PlayerTag = "Player";
        private const float RetreatFraction = 0.6f;

        [SerializeField] private EnemyData _data;
        [SerializeField] private Health _health;
        [Tooltip("Optional. Falls back to the object tagged Player.")]
        [SerializeField] private Transform _target;

        private Rigidbody2D _body;

        public Vector2 Velocity => _body.linearVelocity;
        public Transform Target => _target;
        /// <summary>When true the enemy stands still (e.g. while a fuse burns). Reset on enable.</summary>
        public bool Halted { get; set; }
        /// <summary>True while running in a straight line (swarm event) instead of chasing. Reset on enable.</summary>
        public bool IsPassingThrough { get; private set; }

        private Vector2 _passVelocity;

        private void Awake() => _body = GetComponent<Rigidbody2D>();

        private void OnEnable()
        {
            Halted = false;
            IsPassingThrough = false;
            _health.Initialize(_data.MaxHealth);
            if (_target == null)
            {
                var player = GameObject.FindWithTag(PlayerTag);
                if (player != null) _target = player.transform;
            }
        }

        /// <summary>Used by spawners to assign the target directly.</summary>
        public void SetTarget(Transform target) => _target = target;

        /// <summary>Run straight in a fixed direction, ignoring the target (swarm event).</summary>
        public void SetPassThrough(Vector2 direction, float speed)
        {
            IsPassingThrough = true;
            _passVelocity = direction.normalized * speed;
        }

        private void FixedUpdate()
        {
            if (IsPassingThrough && !_health.IsDead)
            {
                _body.linearVelocity = _passVelocity;
                return;
            }

            if (_target == null || _health.IsDead || Halted)
            {
                _body.linearVelocity = Vector2.zero;
                return;
            }

            Vector2 toTarget = (Vector2)_target.position - _body.position;
            float distance = toTarget.magnitude;
            if (distance < 0.1f)
            {
                _body.linearVelocity = Vector2.zero;
                return;
            }

            float keep = _data.PreferredDistance;
            float direction = 1f;                                   // approach
            if (keep > 0f)
            {
                if (distance < keep * RetreatFraction) direction = -1f; // too close: back off
                else if (distance <= keep) direction = 0f;              // in the band: hold
            }
            _body.linearVelocity = toTarget / distance * (_data.MoveSpeed * direction);
        }
    }
}
