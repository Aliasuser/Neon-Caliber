using System;
using System.Collections.Generic;
using NeonCaliber.Enemies;
using UnityEngine;

namespace NeonCaliber.Spawning
{
    /// <summary>What to spawn and how fast. (Will grow into a time-based wave table.)</summary>
    [CreateAssetMenu(menuName = "Neon Caliber/Wave Data", fileName = "WaveData")]
    public class WaveData : ScriptableObject
    {
        [Serializable]
        public class SpawnEntry
        {
            public EnemyDeath Prefab;
            [Tooltip("Relative chance of this enemy being picked.")]
            [Min(0f)] public float Weight = 1f;
        }

        public List<SpawnEntry> Enemies = new List<SpawnEntry>();
        [Tooltip("Seconds between spawns.")]
        [Min(0.05f)] public float SpawnInterval = 1f;
        [Tooltip("No new spawns while this many are alive.")]
        [Min(1)] public int MaxAlive = 25;
        [Tooltip("World units outside the camera edge to spawn at.")]
        [Min(0f)] public float SpawnMargin = 1.5f;

        /// <summary>Weighted random pick; null if nothing is spawnable.</summary>
        public EnemyDeath PickEnemy()
        {
            float total = 0f;
            foreach (var e in Enemies) if (e.Prefab != null) total += e.Weight;
            if (total <= 0f) return null;

            float roll = UnityEngine.Random.value * total;
            foreach (var e in Enemies)
            {
                if (e.Prefab == null) continue;
                roll -= e.Weight;
                if (roll <= 0f) return e.Prefab;
            }
            return Enemies[Enemies.Count - 1].Prefab;
        }
    }
}
