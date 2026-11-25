using System;
using NeonCaliber.Player;
using UnityEngine;

namespace NeonCaliber.Upgrades
{
    /// <summary>Pooled XP pickup. Sits still until the player is in range, then accelerates to them.</summary>
    public class XpGem : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float _maxSpeed = 14f;
        [SerializeField, Min(0.1f)] private float _acceleration = 40f;
        [SerializeField, Min(0.05f)] private float _collectDistance = 0.35f;

        private int _value;
        private Transform _target;
        private PlayerExperience _experience;
        private float _magnetRadius;
        private Action<XpGem> _release;
        private float _speed;
        private bool _attracted;

        public void Init(int value, Transform target, PlayerExperience experience, float magnetRadius, Action<XpGem> release)
        {
            _value = value;
            _target = target;
            _experience = experience;
            _magnetRadius = magnetRadius;
            _release = release;
            _speed = 0f;
            _attracted = false;
        }

        private void Update()
        {
            if (_target == null) return;

            Vector2 toTarget = (Vector2)(_target.position - transform.position);
            float distance = toTarget.magnitude;

            if (!_attracted && distance <= _magnetRadius) _attracted = true;
            if (!_attracted) return;

            if (distance <= _collectDistance)
            {
                _experience.Add(_value);
                _release?.Invoke(this);
                return;
            }

            _speed = Mathf.Min(_maxSpeed, _speed + _acceleration * Time.deltaTime);
            transform.position += (Vector3)(toTarget / distance * Mathf.Min(_speed * Time.deltaTime, distance));
        }
    }
}
