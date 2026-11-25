using UnityEngine;

namespace NeonCaliber.Combat
{
    /// <summary>Briefly tints a sprite when its Health takes damage.</summary>
    public class DamageFlash : MonoBehaviour
    {
        [SerializeField] private Health _health;
        [SerializeField] private SpriteRenderer _sprite;
        [SerializeField] private Color _flashColor = new Color32(0xFF, 0x2A, 0x85, 0xFF); // Neon Magenta
        [SerializeField, Min(0.01f)] private float _duration = 0.08f;

        private Color _baseColor;
        private float _flashEndTime;

        private void Awake() => _baseColor = _sprite.color;

        private void OnEnable() => _health.Damaged += OnDamaged;

        private void OnDisable()
        {
            _health.Damaged -= OnDamaged;
            _sprite.color = _baseColor;
        }

        private void OnDamaged(float amount, float remaining)
        {
            _sprite.color = _flashColor;
            _flashEndTime = Time.time + _duration;
        }

        private void Update()
        {
            if (_sprite.color != _baseColor && Time.time >= _flashEndTime) _sprite.color = _baseColor;
        }
    }
}
