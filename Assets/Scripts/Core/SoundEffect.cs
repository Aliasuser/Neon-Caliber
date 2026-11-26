using UnityEngine;

namespace NeonCaliber.Core
{
    /// <summary>A sound with variations: random clip (never the same twice in a row), random pitch, rate limit.</summary>
    [CreateAssetMenu(menuName = "Neon Caliber/Sound Effect", fileName = "SoundEffect")]
    public class SoundEffect : ScriptableObject
    {
        public AudioClip[] Clips;
        [Range(0f, 1f)] public float Volume = 0.6f;
        [Tooltip("Random pitch between x and y.")]
        public Vector2 PitchRange = new Vector2(0.95f, 1.05f);
        [Tooltip("Ignore new plays within this many seconds of the last one (stops stacking, e.g. multishot).")]
        [Min(0f)] public float MinInterval = 0.03f;

        private int _lastIndex = -1;

        public AudioClip PickClip()
        {
            if (Clips == null || Clips.Length == 0) return null;
            if (Clips.Length == 1) return Clips[0];

            int index = Random.Range(0, Clips.Length - 1);
            if (index >= _lastIndex && _lastIndex >= 0) index++; // skip the previous clip
            _lastIndex = index;
            return Clips[index];
        }
    }
}
