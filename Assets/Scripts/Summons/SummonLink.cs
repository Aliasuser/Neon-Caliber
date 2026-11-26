using UnityEngine;

namespace NeonCaliber.Summons
{
    /// <summary>Shared switch: when on, summon hits count as weapon hits (Generation 0) and trigger on-hit perks.</summary>
    public static class SummonLink
    {
        public static bool InheritsOnHitPerks { get; set; }

        /// <summary>Generation summons should give their hits/projectiles right now.</summary>
        public static int HitGeneration => InheritsOnHitPerks ? 0 : 1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetState() => InheritsOnHitPerks = false;
    }
}
