using NeonCaliber.Spawning;
using TMPro;
using UnityEngine;

namespace NeonCaliber.UI
{
    /// <summary>Flashes "SWARM INCOMING" with an arrow toward where the pack comes from. Display only.</summary>
    public class SwarmWarningView : MonoBehaviour
    {
        [SerializeField] private SwarmEvent _swarm;
        [SerializeField] private TMP_Text _label;
        [Tooltip("Optional. Rotated to point at the side the swarm enters from.")]
        [SerializeField] private RectTransform _arrow;
        [SerializeField, Min(0.1f)] private float _showTime = 2.5f;
        [SerializeField, Min(0.05f)] private float _blinkPeriod = 0.25f;

        private float _hideAt = -1f;

        private void Awake() => SetVisible(false);
        private void OnEnable() => _swarm.SwarmIncoming += OnIncoming;
        private void OnDisable() => _swarm.SwarmIncoming -= OnIncoming;

        private void OnIncoming(Vector2 travelDirection)
        {
            _hideAt = Time.time + _showTime;
            if (_arrow != null)
            {
                Vector2 from = -travelDirection; // point at the entry side
                _arrow.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(from.y, from.x) * Mathf.Rad2Deg);
            }
            SetVisible(true);
        }

        private void Update()
        {
            if (_hideAt < 0f) return;
            if (Time.time >= _hideAt) { _hideAt = -1f; SetVisible(false); return; }
            bool on = Mathf.Repeat(Time.time, _blinkPeriod * 2f) < _blinkPeriod;
            _label.enabled = on;
            if (_arrow != null) _arrow.gameObject.SetActive(on);
        }

        private void SetVisible(bool visible)
        {
            _label.enabled = visible;
            if (_arrow != null) _arrow.gameObject.SetActive(visible);
        }
    }
}
