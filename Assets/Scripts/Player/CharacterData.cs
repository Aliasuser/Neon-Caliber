using UnityEngine;

namespace NeonCaliber.Player
{
    [CreateAssetMenu(menuName = "Neon Caliber/Character Data", fileName = "CharacterData")]
    public class CharacterData : ScriptableObject
    {
        [Tooltip("World units per second (1 unit = 16 px).")]
        [Min(0f)] public float MoveSpeed = 4.5f;

        [Min(1)] public int MaxHealth = 5;
    }
}
