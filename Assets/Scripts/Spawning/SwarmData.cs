using NeonCaliber.Enemies;
using UnityEngine;

namespace NeonCaliber.Spawning
{
    /// <summary>Timed swarm event: a pack of enemies runs straight across the screen. Avoid or defeat it.</summary>
    [CreateAssetMenu(menuName = "Neon Caliber/Swarm Data", fileName = "SwarmData")]
    public class SwarmData : ScriptableObject
    {
        [Header("Timing (run seconds)")]
        [Min(1f)] public float FirstSwarmTime = 120f;
        [Min(1f)] public float Interval = 120f;
        [Tooltip("Seconds of on-screen warning before the swarm arrives.")]
        [Min(0f)] public float WarningTime = 2f;

        [Header("Pack")]
        public EnemyDeath Prefab;
        [Min(1)] public int BaseCount = 14;
        [Tooltip("Extra enemies added to each later swarm.")]
        [Min(0)] public int CountPerSwarm = 6;
        [Tooltip("Radius of the pack around its centre.")]
        [Min(0f)] public float PackRadius = 2.5f;
        [Min(0.1f)] public float Speed = 6f;
        [Tooltip("Max random offset of the path from the player (world units).")]
        [Min(0f)] public float PathOffset = 2f;
        [Tooltip("Members still alive after this many seconds are removed (no XP).")]
        [Min(1f)] public float Lifetime = 9f;
        [Tooltip("World units outside the camera edge the pack starts at.")]
        [Min(0f)] public float StartMargin = 3f;

        public int CountFor(int swarmIndex) => BaseCount + CountPerSwarm * swarmIndex;
    }
}
