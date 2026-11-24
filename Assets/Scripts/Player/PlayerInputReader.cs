using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NeonCaliber.Player
{
    /// <summary>
    /// Wraps the "Player" action map. Gameplay reads this; nothing else touches devices.
    /// </summary>
    public class PlayerInputReader : MonoBehaviour
    {
        private const string MapName = "Player";

        [SerializeField] private InputActionAsset _actions;

        private InputAction _move;
        private InputAction _aimPoint;
        private InputAction _aimStick;
        private InputAction _fire;
        private InputAction _reload;

        public event Action ReloadPressed;

        public Vector2 Move => _move.ReadValue<Vector2>();
        public Vector2 AimScreenPosition => _aimPoint.ReadValue<Vector2>();
        public Vector2 AimStick => _aimStick.ReadValue<Vector2>();
        /// <summary>Held, or tapped this frame (catches press+release within one frame).</summary>
        public bool FireHeld => _fire.IsPressed() || _fire.WasPressedThisFrame();

        /// <summary>True once the right stick was the last aim input used.</summary>
        public bool UsingStickAim { get; private set; }

        private void Awake()
        {
            var map = _actions.FindActionMap(MapName, throwIfNotFound: true);
            _move = map.FindAction("Move", true);
            _aimPoint = map.FindAction("AimPoint", true);
            _aimStick = map.FindAction("AimStick", true);
            _fire = map.FindAction("Fire", true);
            _reload = map.FindAction("Reload", true);
        }

        private void OnEnable()
        {
            _reload.performed += OnReload;
            _aimPoint.performed += OnAimPoint;
            _aimStick.performed += OnAimStick;
            _actions.FindActionMap(MapName).Enable();
        }

        private void OnDisable()
        {
            _reload.performed -= OnReload;
            _aimPoint.performed -= OnAimPoint;
            _aimStick.performed -= OnAimStick;
            _actions.FindActionMap(MapName).Disable();
        }

        private void OnReload(InputAction.CallbackContext _) => ReloadPressed?.Invoke();
        private void OnAimPoint(InputAction.CallbackContext _) => UsingStickAim = false;
        private void OnAimStick(InputAction.CallbackContext _) => UsingStickAim = true;
    }
}
