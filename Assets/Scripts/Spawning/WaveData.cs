using NeonCaliber.Enemies;
using UnityEngine;

namespace NeonCaliber.Spawning
{
    /// <summary>What to spawn and how fast. (Will grow into a time-based wave table.)</summary>
    [CreateAssetMenu(menuName = "Neon Caliber/Wave Data", fileName = "WaveData")]
    public class WaveData : ScriptableObject
    {
        public EnemyDeath EnemyPrefab;
        [Tooltip("Seconds between spawns.")]
        [Min(0.05f)] public float SpawnInterval = 1f;
        [Tooltip("No new spawns while this many are alive.")]
        [Min(1)] public int MaxAlive = 25;
        [Tooltip("World units outside the camera edge to spawn at.")]
        [Min(0f)] public float SpawnMargin = 1.5f;
    }
}
