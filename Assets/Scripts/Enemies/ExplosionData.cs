using UnityEngine;

namespace NeonCaliber.Enemies
{
    [CreateAssetMenu(menuName = "Neon Caliber/Explosion Data", fileName = "ExplosionData")]
    public class ExplosionData : ScriptableObject
    {
        [Tooltip("Distance to the player that starts the fuse.")]
        [Min(0.1f)] public float TriggerRange = 1.3f;
        [Tooltip("Seconds of blinking before it blows up.")]
        [Min(0f)] public float FuseTime = 0.7f;
        [Min(0.1f)] public float Radius = 1.8f;
        [Min(0f)] public float PlayerDamage = 2f;
        [Tooltip("Damage to other enemies caught in the blast.")]
        [Min(0f)] public float EnemyDamage = 40f;
    }
}
