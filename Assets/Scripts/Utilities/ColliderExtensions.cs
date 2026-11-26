using UnityEngine;

namespace NeonCaliber.Utilities
{
    public static class ColliderExtensions
    {
        /// <summary>
        /// The entity a collider belongs to: its Rigidbody2D's transform (or the collider's own transform).
        /// Use instead of transform.root — pooled objects live under a shared pool parent.
        /// </summary>
        public static Transform Entity(this Collider2D collider) =>
            collider.attachedRigidbody != null ? collider.attachedRigidbody.transform : collider.transform;
    }
}
