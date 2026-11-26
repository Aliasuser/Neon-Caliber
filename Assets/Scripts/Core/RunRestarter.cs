using NeonCaliber.Combat;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace NeonCaliber.Core
{
    /// <summary>After death or dawn, listens for the Menu/Restart action and reloads the scene for a fresh run.</summary>
    public class RunRestarter : MonoBehaviour
    {
        private const string MapName = "Menu";
        private const string ActionName = "Restart";

        [SerializeField] private InputActionAsset _actions;
        [SerializeField] private Health _playerHealth;
        [SerializeField] private RunTimer _timer;
        [Tooltip("Real-time seconds before restart is accepted, so held keys don't skip the end screen.")]
        [SerializeField, Min(0f)] private float _inputDelay = 0.6f;

        private InputActionMap _map;
        private InputAction _restart;
        private float _acceptAfter = float.PositiveInfinity;

        private void Awake()
        {
            _map = _actions.FindActionMap(MapName, true);
            _restart = _map.FindAction(ActionName, true);
        }

        private void OnEnable()
        {
            _playerHealth.Died += OnRunEnded;
            _timer.Finished += OnRunEnded;
            _restart.performed += OnRestart;
        }

        private void OnDisable()
        {
            _playerHealth.Died -= OnRunEnded;
            _timer.Finished -= OnRunEnded;
            _restart.performed -= OnRestart;
            _map.Disable();
        }

        private void OnRunEnded()
        {
            _acceptAfter = Time.unscaledTime + _inputDelay;
            _map.Enable();
        }

        private void OnRestart(InputAction.CallbackContext _)
        {
            if (Time.unscaledTime < _acceptAfter) return;

            _map.Disable();
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
