using System;
using UnityEngine;

namespace NeonCaliber.Core
{
    /// <summary>Counts the run down from RunData.DurationSeconds (scaled time) and announces when it hits zero.</summary>
    public class RunTimer : MonoBehaviour
    {
        [SerializeField] private RunData _run;

        public event Action Finished;

        public float Remaining { get; private set; }
        public float Elapsed => _run.DurationSeconds - Remaining;
        public bool IsFinished { get; private set; }

        private void Awake() => Remaining = _run.DurationSeconds;

        private void Update()
        {
            if (IsFinished) return;

            Remaining = Mathf.Max(0f, Remaining - Time.deltaTime);
            if (Remaining > 0f) return;

            IsFinished = true;
            Finished?.Invoke();
        }
    }
}
