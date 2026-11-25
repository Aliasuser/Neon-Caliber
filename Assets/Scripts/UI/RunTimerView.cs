using NeonCaliber.Core;
using TMPro;
using UnityEngine;

namespace NeonCaliber.UI
{
    /// <summary>Shows the remaining run time as mm:ss. Display only.</summary>
    public class RunTimerView : MonoBehaviour
    {
        [SerializeField] private RunTimer _timer;
        [SerializeField] private TMP_Text _label;

        private int _shownSeconds = -1;

        private void Update()
        {
            int seconds = Mathf.CeilToInt(_timer.Remaining);
            if (seconds == _shownSeconds) return;

            _shownSeconds = seconds;
            _label.text = $"{seconds / 60:00}:{seconds % 60:00}"; // once per second, allocation is negligible
        }
    }
}
