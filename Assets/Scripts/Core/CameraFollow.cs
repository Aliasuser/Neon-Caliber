using UnityEngine;

namespace NeonCaliber.Core
{
    /// <summary>Smoothly follows a target on the XY plane.</summary>
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [Tooltip("Seconds to roughly reach the target. 0 = locked.")]
        [SerializeField, Min(0f)] private float _smoothTime = 0.12f;

        private Vector3 _velocity;

        private void LateUpdate()
        {
            if (_target == null) return;
            Vector3 goal = new Vector3(_target.position.x, _target.position.y, transform.position.z);
            transform.position = _smoothTime > 0f
                ? Vector3.SmoothDamp(transform.position, goal, ref _velocity, _smoothTime)
                : goal;
        }
    }
}
