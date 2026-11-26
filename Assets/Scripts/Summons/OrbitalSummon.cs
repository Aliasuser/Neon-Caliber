using UnityEngine;

namespace NeonCaliber.Summons
{
    /// <summary>Summon: spins its blade children in a circle around the player.</summary>
    public class OrbitalSummon : MonoBehaviour
    {
        private const string PlayerTag = "Player";

        [SerializeField] private OrbitalBlade[] _blades;
        [SerializeField, Min(0.2f)] private float _radius = 1.6f;
        [Tooltip("Degrees per second.")]
        [SerializeField] private float _speed = 200f;

        private Transform _player;
        private float _angle;

        private void Awake() => _player = GameObject.FindWithTag(PlayerTag).transform;

        private void LateUpdate()
        {
            transform.position = _player.position;
            _angle = (_angle + _speed * Time.deltaTime) % 360f;

            for (int i = 0; i < _blades.Length; i++)
            {
                float a = (_angle + i * 360f / _blades.Length) * Mathf.Deg2Rad;
                Vector2 offset = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * _radius;
                _blades[i].Body.MovePosition((Vector2)_player.position + offset);
                _blades[i].transform.Rotate(0f, 0f, -540f * Time.deltaTime); // spin the sprite
            }
        }
    }
}
