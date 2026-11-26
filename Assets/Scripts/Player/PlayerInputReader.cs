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
        private const string DebugMapName = "Debug";
        private const int WeaponSlots = 3;

        [SerializeField] private InputActionAsset _actions;
        [Tooltip("Enables the optional Debug map (number keys switch weapons).")]
        [SerializeField] private bool _enableDebugActions = true;

        private InputAction _move;
        private InputAction _aimPoint;
        private InputAction _aimStick;
        private InputAction _fire;
        private InputAction _reload;
        private InputActionMap _debugMap;
        private readonly InputAction[] _weaponSlots = new InputAction[WeaponSlots];

        public event Action ReloadPressed;
        /// <summary>(slot index 0-2) a debug weapon-slot key was pressed.</summary>
        public event Action<int> WeaponSlotPressed;

        public Vector2 Move => _move.ReadValue<Vector2>();
        public Vector2 AimScreenPosition => _aimPoint.ReadValue<Vector2>();
        public Vector2 AimStick => _aimStick.ReadValue<Vector2>();
        /// <summary>Held, or tapped this frame (catches press+release within one frame).</summary>
        public bool FireHeld => _fire.IsPressed() || _fire.WasPressedThisFrame();
        /// <summary>True only on the frame the trigger went down.</summary>
        public bool FirePressedThisFrame => _fire.WasPressedThisFrame();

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

            _debugMap = _enableDebugActions ? _actions.FindActionMap(DebugMapName, throwIfNotFound: false) : null;
            for (int i = 0; _debugMap != null && i < WeaponSlots; i++)
                _weaponSlots[i] = _debugMap.FindAction("WeaponSlot" + (i + 1), throwIfNotFound: false);
        }

        private void OnEnable()
        {
            _reload.performed += OnReload;
            _aimPoint.performed += OnAimPoint;
            _aimStick.performed += OnAimStick;
            _actions.FindActionMap(MapName).Enable();
            if (_debugMap == null) return;
            if (_weaponSlots[0] != null) _weaponSlots[0].performed += OnSlot1;
            if (_weaponSlots[1] != null) _weaponSlots[1].performed += OnSlot2;
            if (_weaponSlots[2] != null) _weaponSlots[2].performed += OnSlot3;
            _debugMap.Enable();
        }

        private void OnDisable()
        {
            _reload.performed -= OnReload;
            _aimPoint.performed -= OnAimPoint;
            _aimStick.performed -= OnAimStick;
            _actions.FindActionMap(MapName).Disable();
            if (_debugMap == null) return;
            if (_weaponSlots[0] != null) _weaponSlots[0].performed -= OnSlot1;
            if (_weaponSlots[1] != null) _weaponSlots[1].performed -= OnSlot2;
            if (_weaponSlots[2] != null) _weaponSlots[2].performed -= OnSlot3;
            _debugMap.Disable();
        }

        private void OnSlot1(InputAction.CallbackContext _) => WeaponSlotPressed?.Invoke(0);
        private void OnSlot2(InputAction.CallbackContext _) => WeaponSlotPressed?.Invoke(1);
        private void OnSlot3(InputAction.CallbackContext _) => WeaponSlotPressed?.Invoke(2);

        private void OnReload(InputAction.CallbackContext _) => ReloadPressed?.Invoke();
        private void OnAimPoint(InputAction.CallbackContext _) => UsingStickAim = false;
        private void OnAimStick(InputAction.CallbackContext _) => UsingStickAim = true;
    }
}
