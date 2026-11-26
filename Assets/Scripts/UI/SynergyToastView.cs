using System.Collections.Generic;
using NeonCaliber.Upgrades;
using TMPro;
using UnityEngine;

namespace NeonCaliber.UI
{
    /// <summary>Shows "SYNERGY: TITLE" + description briefly when a synergy activates. Queues several. Display only.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class SynergyToastView : MonoBehaviour
    {
        [SerializeField] private SynergyEvaluator _evaluator;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _description;
        [SerializeField, Min(0.1f)] private float _holdTime = 2.5f;
        [SerializeField, Min(0.01f)] private float _fadeTime = 0.4f;

        private readonly Queue<SynergyData> _queue = new Queue<SynergyData>();
        private CanvasGroup _group;
        private float _shownAt = -1f;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _group.alpha = 0f;
        }

        private void OnEnable() => _evaluator.SynergyActivated += _queue.Enqueue;
        private void OnDisable() => _evaluator.SynergyActivated -= _queue.Enqueue;

        // Unscaled time: synergies activate while the draft has the game paused.
        private void Update()
        {
            float t = Time.unscaledTime;
            if (_shownAt >= 0f && t - _shownAt >= _holdTime + _fadeTime * 2f) _shownAt = -1f;

            if (_shownAt < 0f)
            {
                _group.alpha = 0f;
                if (_queue.Count == 0) return;
                Show(_queue.Dequeue(), t);
            }

            float age = t - _shownAt;
            float fadeIn = Mathf.Clamp01(age / _fadeTime);
            float fadeOut = Mathf.Clamp01((_holdTime + _fadeTime * 2f - age) / _fadeTime);
            _group.alpha = Mathf.Min(fadeIn, fadeOut);
        }

        private void Show(SynergyData synergy, float now)
        {
            _title.text = $"SYNERGY: {synergy.Title}";
            _description.text = synergy.Description;
            _shownAt = now;
        }
    }
}
