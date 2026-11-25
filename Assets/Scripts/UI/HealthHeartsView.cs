using System.Collections.Generic;
using NeonCaliber.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace NeonCaliber.UI
{
    /// <summary>Row of hearts, one per hit point. Display only — listens to a Health.</summary>
    public class HealthHeartsView : MonoBehaviour
    {
        [SerializeField] private Health _health;
        [SerializeField] private Sprite _fullHeart;
        [SerializeField] private Sprite _emptyHeart;
        [SerializeField] private Vector2 _heartSize = new Vector2(48f, 48f);

        private readonly List<Image> _hearts = new List<Image>();

        private void OnEnable() => _health.Damaged += OnDamaged;
        private void OnDisable() => _health.Damaged -= OnDamaged;

        private void Start() => Refresh();

        private void OnDamaged(float amount, float remaining) => Refresh();

        private void Refresh()
        {
            int max = Mathf.CeilToInt(_health.Max);
            while (_hearts.Count < max) _hearts.Add(CreateHeart(_hearts.Count));

            int current = Mathf.CeilToInt(_health.Current);
            for (int i = 0; i < _hearts.Count; i++)
            {
                _hearts[i].gameObject.SetActive(i < max);
                _hearts[i].sprite = i < current ? _fullHeart : _emptyHeart;
            }
        }

        private Image CreateHeart(int index)
        {
            var go = new GameObject($"Heart_{index}", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);
            go.GetComponent<RectTransform>().sizeDelta = _heartSize;
            var image = go.GetComponent<Image>();
            image.preserveAspect = true;
            image.raycastTarget = false;
            return image;
        }
    }
}
