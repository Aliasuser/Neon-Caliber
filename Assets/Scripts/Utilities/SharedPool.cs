using System.Collections.Generic;
using UnityEngine;

namespace NeonCaliber.Utilities
{
    /// <summary>
    /// One ComponentPool per prefab, shared by every user (e.g. all enemies firing the same bullet).
    /// Pools are recreated if their scene objects were destroyed (scene reload).
    /// </summary>
    public static class SharedPool
    {
        private static readonly Dictionary<Component, object> Pools = new Dictionary<Component, object>();
        private static Transform _root;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetState()
        {
            Pools.Clear();
            _root = null;
        }

        public static ComponentPool<T> Get<T>(T prefab) where T : Component
        {
            if (_root == null)
            {
                Pools.Clear();
                _root = new GameObject("SharedPools").transform;
            }

            if (Pools.TryGetValue(prefab, out var existing)) return (ComponentPool<T>)existing;

            var parent = new GameObject($"Pool_{prefab.name}").transform;
            parent.SetParent(_root, false);
            var pool = new ComponentPool<T>(prefab, parent);
            Pools.Add(prefab, pool);
            return pool;
        }
    }
}
