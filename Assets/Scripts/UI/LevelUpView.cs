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

        private void Awake() => _screen.SetActive(false);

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
                if (used) _cards[i].Bind(offers[i], _manager.StacksOf(offers[i]), _manager.Choose);
            }

            // Keyboard / gamepad: start with the first card selected.
            if (EventSystem.current != null && offers.Count > 0)
                EventSystem.current.SetSelectedGameObject(_cards[0].Button.gameObject);
        }

        private void Hide()
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            _screen.SetActive(false);
        }
    }
}
