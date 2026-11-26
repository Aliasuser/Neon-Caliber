using System.Collections.Generic;
using UnityEngine;

namespace NeonCaliber.Core
{
    /// <summary>Plays 2D sound effects on a small pool of AudioSources. Works while the game is paused.</summary>
    public class SfxPlayer : MonoBehaviour
    {
        [SerializeField, Min(1)] private int _voices = 24;
        [SerializeField, Range(0f, 1f)] private float _masterVolume = 1f;

        private AudioSource[] _sources;
        private int _next;
        private readonly Dictionary<SoundEffect, float> _lastPlayed = new Dictionary<SoundEffect, float>();

        private void Awake()
        {
            _sources = new AudioSource[_voices];
            for (int i = 0; i < _voices; i++)
            {
                var source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0f;
                _sources[i] = source;
            }
        }

        public void Play(SoundEffect sound, float volumeScale = 1f)
        {
            if (sound == null) return;

            float now = Time.unscaledTime;
            if (_lastPlayed.TryGetValue(sound, out float last) && now - last < sound.MinInterval) return;

            AudioClip clip = sound.PickClip();
            if (clip == null) return;
            _lastPlayed[sound] = now;

            AudioSource source = FreeSource();
            source.clip = clip;
            source.volume = sound.Volume * volumeScale * _masterVolume;
            source.pitch = Random.Range(sound.PitchRange.x, sound.PitchRange.y);
            source.Play();
        }

        /// <summary>First idle source; if all are busy, reuse the oldest (round robin).</summary>
        private AudioSource FreeSource()
        {
            for (int i = 0; i < _sources.Length; i++)
            {
                int index = (_next + i) % _sources.Length;
                if (!_sources[index].isPlaying) { _next = (index + 1) % _sources.Length; return _sources[index]; }
            }
            AudioSource oldest = _sources[_next];
            _next = (_next + 1) % _sources.Length;
            return oldest;
        }
    }
}
