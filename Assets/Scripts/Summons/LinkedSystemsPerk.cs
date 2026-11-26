using UnityEngine;

namespace NeonCaliber.Summons
{
    /// <summary>Perk: while present, summon hits trigger on-hit perks like weapon hits do.</summary>
    public class LinkedSystemsPerk : MonoBehaviour
    {
        private void OnEnable() => SummonLink.InheritsOnHitPerks = true;
        private void OnDisable() => SummonLink.InheritsOnHitPerks = false;
    }
}
