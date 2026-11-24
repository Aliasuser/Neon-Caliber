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
                createFunc: () => Object.Instantiate(prefab, parent),
                actionOnGet: item => item.gameObject.SetActive(true),
                actionOnRelease: item => item.gameObject.SetActive(false),
                actionOnDestroy: item => { if (item != null) Object.Destroy(item.gameObject); },
                collectionCheck: false,
                defaultCapacity: defaultCapacity,
                maxSize: maxSize);
        }

        public T Get() => _pool.Get();
        public void Release(T item) => _pool.Release(item);
        public int CountActive => _pool.CountActive;
    }
}
