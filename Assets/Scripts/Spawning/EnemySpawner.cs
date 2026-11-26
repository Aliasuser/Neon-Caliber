using System.Collections.Generic;
using NeonCaliber.Enemies;
using NeonCaliber.Utilities;
using UnityEngine;

namespace NeonCaliber.Spawning
{
    /// <summary>Spawns pooled enemies (weighted by WaveData) just outside the camera view on a timer.</summary>
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private WaveData _wave;
        [SerializeField] private Transform _target;

        private readonly Dictionary<EnemyDeath, ComponentPool<EnemyDeath>> _pools =
            new Dictionary<EnemyDeath, ComponentPool<EnemyDeath>>();
        private Camera _camera;
        private float _nextSpawnTime;

        public int AliveCount
        {
            get
            {
                int alive = 0;
                foreach (var pool in _pools.Values) alive += pool.CountActive;
                return alive;
            }
        }

        private void Awake() => _camera = Camera.main;

        private void Update()
        {
            if (Time.time < _nextSpawnTime || AliveCount >= _wave.MaxAlive) return;

            _nextSpawnTime = Time.time + _wave.SpawnInterval;
            EnemyDeath prefab = _wave.PickEnemy();
            if (prefab != null) Spawn(prefab, RandomOffscreenPoint());
        }

        private void Spawn(EnemyDeath prefab, Vector2 position)
        {
            ComponentPool<EnemyDeath> pool = GetPool(prefab);
            EnemyDeath enemy = pool.Get(position);
            enemy.SetReleaseAction(pool.Release);
            enemy.GetComponent<Rigidbody2D>().position = position;
            enemy.GetComponent<EnemyChaser>().SetTarget(_target);
        }

        private ComponentPool<EnemyDeath> GetPool(EnemyDeath prefab)
        {
            if (_pools.TryGetValue(prefab, out var pool)) return pool;

            var poolRoot = new GameObject($"Pool_{prefab.name}").transform;
            pool = new ComponentPool<EnemyDeath>(prefab, poolRoot, 32, 256);
            _pools.Add(prefab, pool);
            return pool;
        }

        /// <summary>Random point on a rectangle just outside the camera's view.</summary>
        private Vector2 RandomOffscreenPoint()
        {
            float halfH = _camera.orthographicSize + _wave.SpawnMargin;
            float halfW = _camera.orthographicSize * _camera.aspect + _wave.SpawnMargin;
            Vector2 center = _camera.transform.position;

            // Pick a point on the perimeter, weighted by edge length.
            float perimeter = 4f * (halfW + halfH);
            float d = Random.value * perimeter;
            Vector2 offset;
            if (d < 2f * halfW) offset = new Vector2(-halfW + d, halfH);                       // top
            else if ((d -= 2f * halfW) < 2f * halfH) offset = new Vector2(halfW, halfH - d);   // right
            else if ((d -= 2f * halfH) < 2f * halfW) offset = new Vector2(halfW - d, -halfH);  // bottom
            else { d -= 2f * halfW; offset = new Vector2(-halfW, -halfH + d); }                // left

            return center + offset;
        }
    }
}
