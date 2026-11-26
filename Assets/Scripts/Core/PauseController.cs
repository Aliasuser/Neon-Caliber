using System;
using NeonCaliber.Combat;
using NeonCaliber.Player;
using NeonCaliber.Upgrades;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NeonCaliber.Core
{
    /// <summary>
    /// System/Pause (Esc / gamepad Start) toggles a pause during a live run.
    /// Ignored while the level-up draft is open or after the run has ended.
    /// </summary>
    public class PauseController : MonoBehaviour
    {
        private const string MapName = "System";
        private const string ActionName = "Pause";

        [SerializeField] private InputActionAsset _actions;
        [SerializeField] private UpgradeManager _upgrades;
        [Tooltip("Disabled while paused so held Fire doesn't shoot on resume.")]
        [SerializeField] private PlayerInputReader _playerInput;
        [SerializeField] private Health _playerHealth;
        [SerializeField] private RunTimer _timer;

        private InputActionMap _map;
        private InputAction _pause;
        private bool _runOver;

        /// <summary>(isPaused)</summary>
        public event Action<bool> PausedChanged;

        public bool IsPaused { get; private set; }

        private void Awake()
        {
            _map = _actions.FindActionMap(MapName, true);
            _pause = _map.FindAction(ActionName, true);
        }

        private void OnEnable()
        {
            _pause.performed += OnPausePressed;
            _playerHealth.Died += OnRunEnded;
            _timer.Finished += OnRunEnded;
            _map.Enable();
        }

        private void OnDisable()
        {
            _pause.performed -= OnPausePressed;
            _playerHealth.Died -= OnRunEnded;
            _timer.Finished -= OnRunEnded;
            _map.Disable();
        }

        private void OnPausePressed(InputAction.CallbackContext _)
        {
            if (IsPaused) SetPaused(false);
            else if (!_runOver && !_upgrades.IsDraftOpen) SetPaused(true);
        }

        private void OnRunEnded()
        {
            _runOver = true;
            if (IsPaused) SetPaused(false, restoreTime: false); // end screens own timeScale now
        }

        public void SetPaused(bool paused) => SetPaused(paused, restoreTime: true);

        private void SetPaused(bool paused, bool restoreTime)
        {
            if (paused == IsPaused) return;
            IsPaused = paused;
            if (paused) Time.timeScale = 0f;
            else if (restoreTime) Time.timeScale = 1f;
            _playerInput.enabled = !paused;
            PausedChanged?.Invoke(paused);
        }
    }
}
