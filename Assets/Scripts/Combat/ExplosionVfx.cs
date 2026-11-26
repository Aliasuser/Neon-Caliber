using System;
using UnityEngine;

namespace NeonCaliber.Combat
{
    /// <summary>Pooled blast flash: grows to the explosion radius and fades out, then releases itself.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class ExplosionVfx : MonoBehaviour
    {
        [SerializeField, Min(0.05f)] private float _duration = 0.3f;
        [SerializeField, Range(0f, 1f)] private float _startScale = 0.5f;

        private SpriteRenderer _sprite;
        private Action<ExplosionVfx> _release;
        private float _startTime;
        private float _fullScale;
        private Color _color;

        private void Awake()
        {
            _sprite = GetComponent<SpriteRenderer>();
            _color = _sprite.color;
        }

        public void Play(float radius, Action<ExplosionVfx> release)
        {
            _release = release;
            _startTime = Time.time;
            float spriteDiameter = Mathf.Max(0.01f, _sprite.sprite.bounds.size.x);
            _fullScale = radius * 2f / spriteDiameter;
            Apply(0f);
        }

        private void Update()
        {
            float t = (Time.time - _startTime) / _duration;
            if (t >= 1f) { _release?.Invoke(this); return; }
            Apply(t);
        }

        private void Apply(float t)
        {
            float eased = 1f - (1f - t) * (1f - t);
            transform.localScale = Vector3.one * (_fullScale * Mathf.Lerp(_startScale, 1f, eased));
            _sprite.color = new Color(_color.r, _color.g, _color.b, _color.a * (1f - t * t)); // stays bright, fades late
        }
    }
}
