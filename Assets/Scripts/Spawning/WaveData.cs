using System;
using System.Collections.Generic;
using NeonCaliber.Enemies;
using UnityEngine;

namespace NeonCaliber.Spawning
{
    /// <summary>
    /// What to spawn and how fast. With Stages, spawn rate, cap and enemy mix change over the run;
    /// without them the flat fallback fields apply.
    /// </summary>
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

        [Serializable]
        public class WaveStage
        {
            [Tooltip("Seconds into the run when this stage begins.")]
            [Min(0f)] public float StartTime;
            [Min(0.05f)] public float SpawnInterval = 1f;
            [Min(1)] public int MaxAlive = 25;
            public List<SpawnEntry> Enemies = new List<SpawnEntry>();
        }

        [Header("Fallback (used when Stages is empty)")]
        public List<SpawnEntry> Enemies = new List<SpawnEntry>();
        [Tooltip("Seconds between spawns.")]
        [Min(0.05f)] public float SpawnInterval = 1f;
        [Tooltip("No new spawns while this many are alive.")]
        [Min(1)] public int MaxAlive = 25;

        [Header("Time-based ramp")]
        [Tooltip("Sorted by StartTime, ascending.")]
        public List<WaveStage> Stages = new List<WaveStage>();
        [Tooltip("Interval and max-alive ease toward the next stage. Enemy weights always switch at stage boundaries.")]
        public bool BlendBetweenStages = true;

        [Header("Placement")]
        [Tooltip("World units outside the camera edge to spawn at.")]
        [Min(0f)] public float SpawnMargin = 1.5f;

        public bool HasStages => Stages != null && Stages.Count > 0;

        /// <summary>Index of the active stage at this run time; -1 when there are no stages.</summary>
        public int GetStageIndex(float elapsed)
        {
            if (!HasStages) return -1;
            for (int i = Stages.Count - 1; i > 0; i--)
                if (Stages[i].StartTime <= elapsed) return i;
            return 0;
        }

        public float GetSpawnInterval(float elapsed)
        {
            int i = GetStageIndex(elapsed);
            if (i < 0) return SpawnInterval;
            float t = GetBlendT(i, elapsed);
            return t <= 0f ? Stages[i].SpawnInterval : Mathf.Lerp(Stages[i].SpawnInterval, Stages[i + 1].SpawnInterval, t);
        }

        public int GetMaxAlive(float elapsed)
        {
            int i = GetStageIndex(elapsed);
            if (i < 0) return MaxAlive;
            float t = GetBlendT(i, elapsed);
            return t <= 0f ? Stages[i].MaxAlive : Mathf.RoundToInt(Mathf.Lerp(Stages[i].MaxAlive, Stages[i + 1].MaxAlive, t));
        }

        /// <summary>Weighted pick for the stage active at <paramref name="elapsed"/>; roll01 is a 0-1 random number.</summary>
        public EnemyDeath PickEnemy(float elapsed, float roll01)
        {
            int i = GetStageIndex(elapsed);
            return PickWeighted(i < 0 ? Enemies : Stages[i].Enemies, roll01);
        }

        /// <summary>Weighted random pick from the fallback list; null if nothing is spawnable.</summary>
        public EnemyDeath PickEnemy() => PickEnemy(0f, UnityEngine.Random.value);

        private float GetBlendT(int index, float elapsed)
        {
            if (!BlendBetweenStages || index >= Stages.Count - 1) return 0f;
            float start = Stages[index].StartTime;
            float end = Stages[index + 1].StartTime;
            return end > start ? Mathf.InverseLerp(start, end, elapsed) : 0f;
        }

        private static EnemyDeath PickWeighted(List<SpawnEntry> entries, float roll01)
        {
            float total = 0f;
            for (int i = 0; i < entries.Count; i++)
                if (entries[i].Prefab != null && entries[i].Weight > 0f) total += entries[i].Weight;
            if (total <= 0f) return null;

            float roll = roll01 * total;
            EnemyDeath last = null;
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Prefab == null || entries[i].Weight <= 0f) continue;
                last = entries[i].Prefab;
                roll -= entries[i].Weight;
                if (roll <= 0f) return last;
            }
            return last;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            for (int i = 1; Stages != null && i < Stages.Count; i++)
                if (Stages[i].StartTime < Stages[i - 1].StartTime)
                    Debug.LogWarning($"{name}: Stages must be sorted by StartTime (stage {i} starts before stage {i - 1}).", this);
        }
#endif
    }
}
