using NeonCaliber.Core;
using UnityEngine;

namespace NeonCaliber.UI
{
    /// <summary>Shows the pause overlay (with the detailed upgrade list) while the game is paused.</summary>
    public class PauseScreenView : MonoBehaviour
    {
        [SerializeField] private PauseController _pause;
        [Tooltip("Screen object toggled on/off (should not be this object).")]
        [SerializeField] private GameObject _screen;
        [SerializeField] private OwnedUpgradesView _list;

        private void Awake() => _screen.SetActive(false);
        private void OnEnable() => _pause.PausedChanged += OnPausedChanged;
        private void OnDisable() => _pause.PausedChanged -= OnPausedChanged;

        private void OnPausedChanged(bool paused)
        {
            _screen.SetActive(paused);
            if (paused && _list != null) _list.Refresh();
        }
    }
}
