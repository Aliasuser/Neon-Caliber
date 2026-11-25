using UnityEngine;
using UnityEngine.Pool;

namespace NeonCaliber.Utilities
{
    /// <summary>Thin wrapper over UnityEngine.Pool.ObjectPool for prefab components.</summary>
    public class ComponentPool<T> where T : Component
    {
        private readonly ObjectPool<T> _pool;

        public ComponentPool(T prefab, Transform parent, int defaultCapacity = 32, int maxSize = 512)
        {
            _pool = new ObjectPool<T>(
                createFunc: () =>
                {
                    T item = Object.Instantiate(prefab, parent);
                    item.gameObject.SetActive(false);
                    return item;
                },
                actionOnRelease: item => item.gameObject.SetActive(false),
                actionOnDestroy: item => { if (item != null) Object.Destroy(item.gameObject); },
                collectionCheck: false,
                defaultCapacity: defaultCapacity,
                maxSize: maxSize);
        }

        /// <summary>Get an active instance (position unchanged).</summary>
        public T Get()
        {
            T item = _pool.Get();
            item.gameObject.SetActive(true);
            return item;
        }

        /// <summary>Get an instance placed at <paramref name="position"/> before it is activated.</summary>
        public T Get(Vector3 position)
        {
            T item = _pool.Get();
            item.transform.position = position;
            item.gameObject.SetActive(true);
            return item;
        }

        public void Release(T item) => _pool.Release(item);
        public int CountActive => _pool.CountActive;
        public int CountInactive => _pool.CountInactive;
    }
}
