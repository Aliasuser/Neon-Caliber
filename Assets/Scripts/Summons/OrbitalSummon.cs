using UnityEngine;

namespace NeonCaliber.Summons
{
    /// <summary>
    /// Summon: spins its blade children in a circle around the player.
    /// Blades are kinematic bodies driven in FixedUpdate (position and spin) and interpolated,
    /// so the orbit stays smooth whether the player is moving or standing still.
    /// </summary>
    public class OrbitalSummon : MonoBehaviour
    {
        private const string PlayerTag = "Player";

        [SerializeField] private OrbitalBlade[] _blades;
        [SerializeField, Min(0.2f)] private float _radius = 1.6f;
        [Tooltip("Orbit speed, degrees per second.")]
        [SerializeField] private float _speed = 200f;
        [Tooltip("Blade sprite spin, degrees per second (negative = clockwise).")]
        [SerializeField] private float _spinSpeed = -540f;

        private Rigidbody2D _playerBody;
        private Transform _player;
        private float _angle;
        private float _spin;

        private void Awake()
        {
            var player = GameObject.FindWithTag(PlayerTag);
            _player = player.transform;
            _playerBody = player.GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            for (int i = 0; i < _blades.Length; i++)
            {
                Rigidbody2D body = _blades[i].Body;
                body.bodyType = RigidbodyType2D.Kinematic;
                body.interpolation = RigidbodyInterpolation2D.Interpolate;
                body.position = BladePosition(i); // start on the ring, no sweep from the origin
            }
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            _angle = (_angle + _speed * dt) % 360f;
            _spin = (_spin + _spinSpeed * dt) % 360f;

            for (int i = 0; i < _blades.Length; i++)
            {
                Rigidbody2D body = _blades[i].Body;
                body.MovePosition(BladePosition(i));
                body.MoveRotation(_spin);
            }
        }

        private Vector2 BladePosition(int index)
        {
            Vector2 center = _playerBody != null ? _playerBody.position : (Vector2)_player.position;
            float a = (_angle + index * 360f / _blades.Length) * Mathf.Deg2Rad;
            return center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * _radius;
        }
    }
}
