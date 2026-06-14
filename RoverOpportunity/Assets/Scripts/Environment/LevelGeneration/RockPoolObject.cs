using System;
using Framework.DeliverSystem;
using UnityEngine;

using Framework.ObjectPooling;

namespace Environment.LevelGeneration
{
    public class RockPoolObject : MonoBehaviour, IPoolable<RockPoolObject>
    {
        [field: SerializeField] public Rock Rock { get; private set; }

        private ObjectPool<RockPoolObject> _pool;

        private void Awake() => Rock.SetPoolObject(this);

        public void Create(Vector3 position, Quaternion rotation, ObjectPool<RockPoolObject> objectPool)
        {
            transform.position = position;
            transform.rotation = rotation;
            _pool = objectPool;
        }

        public void Delete() => Destroy(gameObject);

        public void Activate() => gameObject.SetActive(true);

        public void Deactivate()
        {
            transform.SetParent(_pool.transform);
            transform.position = Vector3.one * 1000;
            gameObject.SetActive(false);
        }

        public void ReturnToPool() => _pool.ReturnObject(this);
    }
}