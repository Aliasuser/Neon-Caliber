using System.Collections.Generic;
using NeonCaliber.Upgrades;
using UnityEngine;
using UnityEngine.EventSystems;

namespace NeonCaliber.UI
{
    /// <summary>Shows the level-up draft cards while UpgradeManager has a draft open.</summary>
    public class LevelUpView : MonoBehaviour
    {
        [SerializeField] private UpgradeManager _manager;
        [Tooltip("Screen object toggled on/off (should not be this object).")]
        [SerializeField] private GameObject _screen;
        [SerializeField] private UpgradeCardView[] _cards;
        [Tooltip("Real-time seconds the cards ignore clicks after appearing, so a held/spammed Fire can't pick one by accident.")]
        [SerializeField, Min(0f)] private float _pickDelay = 0.8f;

        private float _unlockAt = float.PositiveInfinity;
        private int _shownCount;

        private void Awake() => _screen.SetActive(false);

        // Unscaled time: the draft pauses the game.
        private void Update()
        {
            if (Time.unscaledTime < _unlockAt) return;
            _unlockAt = float.PositiveInfinity;
            SetCardsInteractable(true);

            // Keyboard / gamepad: start with the first card selected (only once picking is allowed).
            if (EventSystem.current != null && _shownCount > 0)
                EventSystem.current.SetSelectedGameObject(_cards[0].Button.gameObject);
        }

        private void OnEnable()
        {
            _manager.DraftOpened += Show;
            _manager.DraftClosed += Hide;
        }

        private void OnDisable()
        {
            _manager.DraftOpened -= Show;
            _manager.DraftClosed -= Hide;
        }

        private void Show(IReadOnlyList<UpgradeData> offers)
        {
            _screen.SetActive(true);
            for (int i = 0; i < _cards.Length; i++)
            {
                bool used = i < offers.Count;
                _cards[i].gameObject.SetActive(used);
                if (used) _cards[i].Bind(offers[i], _manager.StacksOf(offers[i]), _manager.Rarities, _manager.Choose);
            }

            _shownCount = offers.Count;
            SetCardsInteractable(false);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            _unlockAt = Time.unscaledTime + _pickDelay;
        }

        private void SetCardsInteractable(bool value)
        {
            for (int i = 0; i < _cards.Length; i++) _cards[i].SetInteractable(value);
        }

        private void Hide()
        {
            _unlockAt = float.PositiveInfinity;
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            _screen.SetActive(false);
        }
    }
}
