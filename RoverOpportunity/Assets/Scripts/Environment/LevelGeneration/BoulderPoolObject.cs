using UnityEngine;

using Framework.ObjectPooling;

namespace Environment.LevelGeneration
{
    public class BoulderPoolObject : MonoBehaviour, IPoolable<BoulderPoolObject>
    {
        [SerializeField] private Behaviour[] componetns;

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
            foreach (Behaviour behaviour in componetns)
            {
                behaviour.enabled = true;
            }
            
            gameObject.SetActive(true);
        }

        public void Deactivate()
        {
            foreach (Behaviour behaviour in componetns)
            {
                behaviour.enabled = false;
            }
            
            gameObject.SetActive(false);            
        }

        public void ReturnToPool() => _pool.ReturnObject(this);
    }
}