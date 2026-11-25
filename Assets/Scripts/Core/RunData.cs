using UnityEngine;

namespace NeonCaliber.Core
{
    [CreateAssetMenu(menuName = "Neon Caliber/Run Data", fileName = "RunData")]
    public class RunData : ScriptableObject
    {
        [Tooltip("Seconds to survive to reach dawn.")]
        [Min(1f)] public float DurationSeconds = 600f;
    }
}
