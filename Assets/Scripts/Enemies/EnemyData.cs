using UnityEngine;

namespace NeonCaliber.Enemies
{
    [CreateAssetMenu(menuName = "Neon Caliber/Enemy Data", fileName = "EnemyData")]
    public class EnemyData : ScriptableObject
    {
        [Tooltip("World units per second.")]
        [Min(0f)] public float MoveSpeed = 2.2f;
        [Min(1f)] public float MaxHealth = 20f;
    }
}
