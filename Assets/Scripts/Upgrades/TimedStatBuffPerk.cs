using System;
using NeonCaliber.Player;
using UnityEngine;

namespace NeonCaliber.Upgrades
{
    /// <summary>Perk: on a trigger, adds a temporary stat bonus for a few seconds (re-triggering refreshes it).</summary>
    public class TimedStatBuffPerk : MonoBehaviour
    {
        private const string PlayerTag = "Player";

        [SerializeField] private PerkTrigger _trigger = PerkTrigger.ReloadFinished;
        [SerializeField] private StatType _stat = StatType.Damage;
        [Tooltip("Same units as upgrades: 0.5 = +50% for percent stats.")]
        [SerializeField] private float _amount = 0.5f;
        [SerializeField, Min(0.1f)] private float _duration = 2f;

        private PlayerStats _stats;
        private Action<float> _startedHandler;
        private Action _finishedHandler;
        private float _endTime;
        private bool _active;

        public bool IsActive => _active;

        private void Awake() => _stats = GameObject.FindWithTag(PlayerTag).GetComponent<PlayerStats>();

        private void OnEnable() => PerkTriggers.Subscribe(_trigger, Activate, ref _startedHandler, ref _finishedHandler);

        private void OnDisable()
        {
            PerkTriggers.Unsubscribe(ref _startedHandler, ref _finishedHandler);
            Deactivate();
        }

        private void Activate()
        {
            _endTime = Time.time + _duration;
            if (_active) return;
            _active = true;
            _stats.Add(_stat, _amount);
        }

        private void Update()
        {
            if (_active && Time.time >= _endTime) Deactivate();
        }

        private void Deactivate()
        {
            if (!_active) return;
            _active = false;
            _stats.Add(_stat, -_amount);
        }
    }
}
