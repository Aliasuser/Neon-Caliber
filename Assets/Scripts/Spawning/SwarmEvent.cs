using System;
using System.Collections.Generic;
using NeonCaliber.Enemies;
using UnityEngine;

namespace NeonCaliber.Spawning
{
    /// <summary>
    /// Every SwarmData.Interval run-seconds, warns, then sends a pack of pooled enemies straight
    /// across the screen past the player. Leftovers are removed after their lifetime (no XP).
    /// </summary>
    public class SwarmEvent : MonoBehaviour
    {
        [SerializeField] private SwarmData _data;
        [Tooltip("Spawns the pack (its pools) and provides run time.")]
        [SerializeField] private EnemySpawner _spawner;
        [SerializeField] private Transform _player;

        private readonly List<EnemyChaser> _members = new List<EnemyChaser>(64);
        private Camera _camera;
        private int _swarmIndex;
        private bool _warned;
        private float _membersExpireAt;
        private Vector2 _nextDirection;

        /// <summary>(direction the pack will travel) a few seconds before it arrives.</summary>
        public event Action<Vector2> SwarmIncoming;
        /// <summary>(member count) when the pack spawns.</summary>
        public event Action<int> SwarmSpawned;

        private float NextSwarmTime => _data.FirstSwarmTime + _data.Interval * _swarmIndex;

        private void Awake() => _camera = Camera.main;

        private void Update()
        {
            float elapsed = _spawner.Elapsed;

            if (!_warned && elapsed >= NextSwarmTime - _data.WarningTime)
            {
                _warned = true;
                float angle = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                _nextDirection = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                SwarmIncoming?.Invoke(_nextDirection);
            }

            if (_warned && elapsed >= NextSwarmTime)
            {
                SpawnPack(_nextDirection, _data.CountFor(_swarmIndex));
                _swarmIndex++;
                _warned = false;
            }

            if (_members.Count > 0 && elapsed >= _membersExpireAt) RemoveLeftovers();
        }

        private void SpawnPack(Vector2 direction, int count)
        {
            RemoveLeftovers();

            // Start just off-screen behind the player along -direction; aim the path near the player.
            float halfH = _camera.orthographicSize;
            float halfW = halfH * _camera.aspect;
            float reach = Mathf.Abs(direction.x) * halfW + Mathf.Abs(direction.y) * halfH + _data.StartMargin;
            Vector2 side = new Vector2(-direction.y, direction.x);
            Vector2 aimPoint = (Vector2)_player.position + side * UnityEngine.Random.Range(-_data.PathOffset, _data.PathOffset);
            Vector2 center = aimPoint - direction * (reach + _data.PackRadius);

            for (int i = 0; i < count; i++)
            {
                Vector2 position = center + UnityEngine.Random.insideUnitCircle * _data.PackRadius;
                EnemyDeath enemy = _spawner.Spawn(_data.Prefab, position);
                var chaser = enemy.GetComponent<EnemyChaser>();
                chaser.SetPassThrough(direction, _data.Speed);
                _members.Add(chaser);
            }

            _membersExpireAt = _spawner.Elapsed + _data.Lifetime;
            SwarmSpawned?.Invoke(count);
        }

        private void RemoveLeftovers()
        {
            for (int i = 0; i < _members.Count; i++)
            {
                EnemyChaser c = _members[i];
                // Skip members that died and were re-used by the normal spawner (IsPassingThrough resets).
                if (c != null && c.isActiveAndEnabled && c.IsPassingThrough && c.TryGetComponent(out EnemyDeath death))
                    death.RemoveWithoutReward();
            }
            _members.Clear();
        }
    }
}
