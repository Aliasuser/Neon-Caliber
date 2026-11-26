using System;
using NeonCaliber.Core;
using NeonCaliber.Utilities;
using UnityEngine;

namespace NeonCaliber.Combat
{
    /// <summary>
    /// Pooled straight-line projectile. Damages the first IDamageable it touches.
    /// Player-owned hits are announced on CombatEvents.PlayerProjectileHit for perks.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class Projectile : MonoBehaviour
    {
        private const string PlayerTag = "Player";

        private Rigidbody2D _body;
        private Action<Projectile> _release;
        private Transform _ownerRoot;
        private Transform _ignoreRoot;
        private string _targetTag;
        private bool _fromPlayer;
        private float _damage;
        private float _despawnTime;
        private bool _released;

        /// <summary>0 = fired by a weapon; perks set 1+ for spawned projectiles (e.g. shards). Reset by Launch.</summary>
        public int Generation { get; set; }

        private void Awake() => _body = GetComponent<Rigidbody2D>();

        /// <param name="targetTag">If set, only objects with this tag are damaged (e.g. "Player" for enemy shots).</param>
        public void Launch(Vector2 position, Vector2 direction, float speed, float damage, float lifetime,
            Transform ownerRoot, Action<Projectile> release, string targetTag = null)
        {
            _release = release;
            _ownerRoot = ownerRoot;
            _fromPlayer = ownerRoot != null && ownerRoot.CompareTag(PlayerTag);
            _ignoreRoot = null;
            _targetTag = targetTag;
            _damage = damage;
            _despawnTime = Time.time + lifetime;
            _released = false;
            Generation = 0;

            transform.SetPositionAndRotation(position,
                Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg));
            _body.position = position;
            _body.linearVelocity = direction * speed;
        }

        /// <summary>Don't hit this object (e.g. the enemy a shard spawned inside).</summary>
        public void IgnoreTarget(Transform root) => _ignoreRoot = root;

        private void Update()
        {
            if (Time.time >= _despawnTime) Despawn();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_released) return;
            Transform root = other.Entity();
            if (root == _ownerRoot || root == _ignoreRoot) return;
            if (!string.IsNullOrEmpty(_targetTag) && !other.CompareTag(_targetTag)) return;
            if (!other.TryGetComponent(out IDamageable target)) return;

            Vector2 velocity = _body.linearVelocity;
            target.TakeDamage(_damage);

            if (_fromPlayer)
            {
                float speed = velocity.magnitude;
                CombatEvents.RaisePlayerProjectileHit(new ProjectileHit(
                    _body.position, speed > 0f ? velocity / speed : Vector2.right, speed, _damage, Generation, root, _ownerRoot));
            }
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
