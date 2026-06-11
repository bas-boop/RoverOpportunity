using UnityEngine;

using Framework.ObjectPooling;

namespace Environment.LevelGeneration
{
    public class BoulderPoolObject : MonoBehaviour, IPoolable<BoulderPoolObject>
    {
        [SerializeField] private MonoBehaviour[] componetns;

        private ObjectPool<BoulderPoolObject> _pool;
        
        public void Create(Vector3 position, Quaternion rotation, ObjectPool<BoulderPoolObject> objectPool)
        {
            transform.position = position;
            transform.rotation = rotation;
            _pool = objectPool;
        }

        public void Delete()
        {
           Destroy(gameObject);
        }

        public void Activate()
        {
            foreach (MonoBehaviour behaviour in componetns)
            {
                behaviour.enabled = true;
            }
            
            gameObject.SetActive(true);
        }

        public void Deactivate()
        {
            foreach (MonoBehaviour behaviour in componetns)
            {
                behaviour.enabled = false;
            }
            
            gameObject.SetActive(false);            
        }

        public void ReturnToPool() => _pool.ReturnObject(this);
    }
}