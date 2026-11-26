using System.Collections.Generic;
using NeonCaliber.Combat;
using NeonCaliber.Utilities;
using UnityEngine;

namespace NeonCaliber.Summons
{
    /// <summary>Finds damageable enemies (not the player) near a point.</summary>
    public static class SummonTargeting
    {
        private const string PlayerTag = "Player";
        private static readonly List<Collider2D> Hits = new List<Collider2D>(32);

        public static bool IsEnemy(Collider2D c) =>
            !c.isTrigger && !c.CompareTag(PlayerTag) && c.Entity().TryGetComponent(out IDamageable _);

        public static Transform Nearest(Vector2 from, float range)
        {
            Physics2D.OverlapCircle(from, range, ContactFilter2D.noFilter, Hits);
            Transform best = null;
            float bestDistance = float.MaxValue;
            foreach (var c in Hits)
            {
                if (!IsEnemy(c)) continue;
                Transform entity = c.Entity();
                float d = ((Vector2)entity.position - from).sqrMagnitude;
                if (d < bestDistance) { bestDistance = d; best = entity; }
            }
            Hits.Clear();
            return best;
        }
    }
}
