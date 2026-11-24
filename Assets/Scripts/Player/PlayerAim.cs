using UnityEngine;

namespace NeonCaliber.Player
{
    /// <summary>360° aim from mouse or right stick. Rotates the weapon pivot and flips the body sprite.</summary>
    public class PlayerAim : MonoBehaviour
    {
        private const float StickDeadZone = 0.25f;

        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private Transform _weaponPivot;
        [SerializeField] private SpriteRenderer _bodySprite;
        [Tooltip("Enable if the side-facing frames are drawn facing right.")]
        [SerializeField] private bool _spriteFacesRight = true;

        private Camera _camera;

        public Vector2 AimDirection { get; private set; } = Vector2.right;

        private void Awake() => _camera = Camera.main;

        private void Update()
        {
            AimDirection = ReadAimDirection();

            float angle = Mathf.Atan2(AimDirection.y, AimDirection.x) * Mathf.Rad2Deg;
            _weaponPivot.rotation = Quaternion.Euler(0f, 0f, angle);

            if (_bodySprite != null && Mathf.Abs(AimDirection.x) > 0.01f)
                _bodySprite.flipX = (AimDirection.x < 0f) == _spriteFacesRight;
        }

        private Vector2 ReadAimDirection()
        {
            if (_input.UsingStickAim)
            {
                Vector2 stick = _input.AimStick;
                return stick.sqrMagnitude > StickDeadZone * StickDeadZone ? stick.normalized : AimDirection;
            }

            Vector3 screen = _input.AimScreenPosition;
            screen.z = -_camera.transform.position.z;
            Vector2 toCursor = (Vector2)(_camera.ScreenToWorldPoint(screen) - _weaponPivot.position);
            return toCursor.sqrMagnitude > 0.0001f ? toCursor.normalized : AimDirection;
        }
    }
}
