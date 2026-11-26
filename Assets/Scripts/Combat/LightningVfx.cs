using System;
using UnityEngine;

namespace NeonCaliber.Combat
{
    /// <summary>Pooled jagged lightning line between two points; fades out quickly, then releases itself.</summary>
    [RequireComponent(typeof(LineRenderer))]
    public class LightningVfx : MonoBehaviour
    {
        [SerializeField, Min(2)] private int _segments = 6;
        [SerializeField, Min(0f)] private float _jitter = 0.18f;
        [SerializeField, Min(0.02f)] private float _duration = 0.12f;

        private LineRenderer _line;
        private Action<LightningVfx> _release;
        private float _startTime;
        private Color _startColor, _endColor;

        private void Awake()
        {
            _line = GetComponent<LineRenderer>();
            _line.useWorldSpace = true;
            _startColor = _line.startColor;
            _endColor = _line.endColor;
        }

        public void Play(Vector2 from, Vector2 to, Action<LightningVfx> release)
        {
            _release = release;
            _startTime = Time.time;
            _line.positionCount = _segments + 1;

            Vector2 normal = Vector2.Perpendicular((to - from).normalized);
            for (int i = 0; i <= _segments; i++)
            {
                float t = (float)i / _segments;
                Vector2 point = Vector2.Lerp(from, to, t);
                if (i > 0 && i < _segments) point += normal * UnityEngine.Random.Range(-_jitter, _jitter);
                _line.SetPosition(i, point);
            }
            SetAlpha(1f);
        }

        private void Update()
        {
            float t = (Time.time - _startTime) / _duration;
            if (t >= 1f) { _release?.Invoke(this); return; }
            SetAlpha(1f - t);
        }

        private void SetAlpha(float a)
        {
            _line.startColor = new Color(_startColor.r, _startColor.g, _startColor.b, _startColor.a * a);
            _line.endColor = new Color(_endColor.r, _endColor.g, _endColor.b, _endColor.a * a);
        }
    }
}
