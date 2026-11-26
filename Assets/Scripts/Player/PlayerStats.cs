using System;
using NeonCaliber.Upgrades;
using UnityEngine;

namespace NeonCaliber.Player
{
    /// <summary>Runtime stat bonuses from upgrades. Base values stay in ScriptableObjects; systems multiply/add these.</summary>
    public class PlayerStats : MonoBehaviour
    {
        private readonly float[] _bonus = new float[Enum.GetValues(typeof(StatType)).Length];

        /// <summary>(stat, amount just added).</summary>
        public event Action<StatType, float> Changed;

        /// <summary>1 + total percent bonus (e.g. 1.2 after +20%).</summary>
        public float Multiplier(StatType stat) => 1f + _bonus[(int)stat];

        /// <summary>Total flat bonus (e.g. +2 rounds).</summary>
        public float Flat(StatType stat) => _bonus[(int)stat];

        public void Add(StatType stat, float amount)
        {
            if (stat == StatType.None) return;
            _bonus[(int)stat] += amount;
            Changed?.Invoke(stat, amount);
        }
    }
}
