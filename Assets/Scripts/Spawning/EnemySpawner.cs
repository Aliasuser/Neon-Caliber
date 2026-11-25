using NeonCaliber.Enemies;
using NeonCaliber.Utilities;
using UnityEngine;

namespace NeonCaliber.Spawning
{
    /// <summary>Spawns pooled enemies just outside the camera view on a timer.</summary>
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private WaveData _wave;
        [SerializeField] private Transform _target;

        private ComponentPool<EnemyDeath> _pool;
        private System.Action<EnemyDeath> _releaseToPool;
        private Camera _camera;
        private float _nextSpawnTime;

        public int AliveCount => _pool.CountActive;

        private void Awake()
        {
            _camera = Camera.main;
            var poolRoot = new GameObject($"Pool_{_wave.EnemyPrefab.name}").transform;
            _pool = new ComponentPool<EnemyDeath>(_wave.EnemyPrefab, poolRoot, 32, 256);
            _releaseToPool = _pool.Release;
        }

        private void Update()
        {
            if (Time.time < _nextSpawnTime || _pool.CountActive >= _wave.MaxAlive) return;

            _nextSpawnTime = Time.time + _wave.SpawnInterval;
            Spawn(RandomOffscreenPoint());
        }

        private void Spawn(Vector2 position)
        {
            EnemyDeath enemy = _pool.Get(position);
            enemy.SetReleaseAction(_releaseToPool);
            enemy.GetComponent<Rigidbody2D>().position = position;
            enemy.GetComponent<EnemyChaser>().SetTarget(_target);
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
