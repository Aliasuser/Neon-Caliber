using System;
using UnityEngine;

namespace NeonCaliber.Player
{
    /// <summary>Tracks XP and level. Raises events; does not decide what a level-up grants.</summary>
    public class PlayerExperience : MonoBehaviour
    {
        [SerializeField] private LevelCurveData _curve;

        /// <summary>(xp into current level, xp needed for next level, level).</summary>
        public event Action<int, int, int> Changed;
        /// <summary>(new level).</summary>
        public event Action<int> LeveledUp;

        public int Level { get; private set; } = 1;
        public int Xp { get; private set; }
        public int XpToNext => _curve.XpToNextLevel(Level);

        public void Add(int amount)
        {
            if (amount <= 0) return;

            Xp += amount;
            while (Xp >= XpToNext)
            {
                Xp -= XpToNext;
                Level++;
                LeveledUp?.Invoke(Level);
            }
            Changed?.Invoke(Xp, XpToNext, Level);
        }
    }
}
