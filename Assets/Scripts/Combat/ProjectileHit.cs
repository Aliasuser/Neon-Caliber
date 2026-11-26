using UnityEngine;

namespace NeonCaliber.Combat
{
    /// <summary>Data about a player projectile hitting something, passed to perks via CombatEvents.</summary>
    public readonly struct ProjectileHit
    {
        public readonly Vector2 Position;
        public readonly Vector2 Direction;
        public readonly float Speed;
        public readonly float Damage;
        /// <summary>0 = fired by the weapon, 1+ = spawned by a perk (e.g. a shard). Perks use it to avoid chains.</summary>
        public readonly int Generation;
        public readonly Transform Target;
        public readonly Transform OwnerRoot;

        public ProjectileHit(Vector2 position, Vector2 direction, float speed, float damage, int generation,
            Transform target, Transform ownerRoot)
        {
            Position = position;
            Direction = direction;
            Speed = speed;
            Damage = damage;
            Generation = generation;
            Target = target;
            OwnerRoot = ownerRoot;
        }
    }
}
