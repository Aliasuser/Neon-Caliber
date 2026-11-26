using System;
using UnityEngine;

namespace NeonCaliber.Combat
{
    /// <summary>Pooled straight-line projectile. Damages the first IDamageable it touches.</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class Projectile : MonoBehaviour
    {
        private Rigidbody2D _body;
        private Action<Projectile> _release;
        private Transform _ownerRoot;
        private string _targetTag;
        private float _damage;
        private float _despawnTime;
        private bool _released;

        private void Awake() => _body = GetComponent<Rigidbody2D>();

        /// <param name="targetTag">If set, only objects with this tag are damaged (e.g. "Player" for enemy shots).</param>
        public void Launch(Vector2 position, Vector2 direction, float speed, float damage, float lifetime,
            Transform ownerRoot, Action<Projectile> release, string targetTag = null)
        {
            _release = release;
            _ownerRoot = ownerRoot;
            _targetTag = targetTag;
            _damage = damage;
            _despawnTime = Time.time + lifetime;
            _released = false;

            transform.SetPositionAndRotation(position,
                Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg));
            _body.position = position;
            _body.linearVelocity = direction * speed;
        }

        private void Update()
        {
            if (Time.time >= _despawnTime) Despawn();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_released || other.transform.root == _ownerRoot) return;
            if (!string.IsNullOrEmpty(_targetTag) && !other.CompareTag(_targetTag)) return;
            if (!other.TryGetComponent(out IDamageable target)) return;

            target.TakeDamage(_damage);
            Despawn();
        }

        private void Despawn()
        {
            if (_released) return;
            _released = true;
            _body.linearVelocity = Vector2.zero;
            _release?.Invoke(this);
        }
    }
}
