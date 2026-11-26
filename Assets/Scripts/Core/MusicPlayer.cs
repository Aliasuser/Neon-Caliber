using NeonCaliber.Combat;
using NeonCaliber.Upgrades;
using UnityEngine;

namespace NeonCaliber.Core
{
    /// <summary>Loops the run's music; dips during the level-up draft and fades out when the run ends.</summary>
    [RequireComponent(typeof(AudioSource))]
    public class MusicPlayer : MonoBehaviour
    {
        [SerializeField] private AudioClip _track;
        [SerializeField, Range(0f, 1f)] private float _volume = 0.35f;
        [Tooltip("Volume multiplier while the level-up draft is open.")]
        [SerializeField, Range(0f, 1f)] private float _draftDuck = 0.5f;
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 1.2f;

        [Header("Event Sources")]
        [SerializeField] private Health _playerHealth;
        [SerializeField] private RunTimer _timer;
        [SerializeField] private UpgradeManager _upgrades;
        [Tooltip("Optional. Music pauses while the game is paused.")]
        [SerializeField] private PauseController _pause;

        private AudioSource _source;
        private float _targetScale = 1f;
        private float _scale = 1f;

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
            _source.clip = _track;
            _source.loop = true;
            _source.playOnAwake = false;
            _source.spatialBlend = 0f;
            _source.volume = _volume;
        }

        private void Start() => _source.Play();

        private void OnEnable()
        {
            _playerHealth.Died += FadeOut;
            _timer.Finished += FadeOut;
            _upgrades.DraftOpened += OnDraftOpened;
            _upgrades.DraftClosed += OnDraftClosed;
            if (_pause != null) _pause.PausedChanged += OnPausedChanged;
        }

        private void OnDisable()
        {
            _playerHealth.Died -= FadeOut;
            _timer.Finished -= FadeOut;
            _upgrades.DraftOpened -= OnDraftOpened;
            _upgrades.DraftClosed -= OnDraftClosed;
            if (_pause != null) _pause.PausedChanged -= OnPausedChanged;
        }

        private void OnPausedChanged(bool paused)
        {
            if (paused) _source.Pause();
            else _source.UnPause();
        }

        private void OnDraftOpened(System.Collections.Generic.IReadOnlyList<UpgradeData> offers) => _targetScale = _draftDuck;
        private void OnDraftClosed() => _targetScale = 1f;
        private void FadeOut() => _targetScale = 0f;

        // Unscaled time: the game is frozen during the draft and on end screens.
        private void Update()
        {
            _scale = Mathf.MoveTowards(_scale, _targetScale, Time.unscaledDeltaTime / _fadeSeconds);
            _source.volume = _volume * _scale;
        }
    }
}
