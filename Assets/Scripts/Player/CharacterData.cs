using UnityEngine;

namespace NeonCaliber.Player
{
    [CreateAssetMenu(menuName = "Neon Caliber/Character Data", fileName = "CharacterData")]
    public class CharacterData : ScriptableObject
    {
        [Tooltip("World units per second (1 unit = 16 px).")]
        [Min(0f)] public float MoveSpeed = 4.5f;

        [Min(1)] public int MaxHealth = 5;

        [Tooltip("Weapon equipped at the start of a run.")]
        public NeonCaliber.Combat.WeaponData StartingWeapon;

        [Tooltip("XP gems within this distance fly to the player.")]
        [Min(0f)] public float PickupRadius = 2.5f;
    }
}
