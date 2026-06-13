using UnityEngine;

using Framework.ObjectPooling;

namespace Environment.LevelGeneration
{
    public class BoulderPoolObject : MonoBehaviour, IPoolable<BoulderPoolObject>
    {
        [SerializeField] private Behaviour[] componetns; // all colliders and visuals
        [SerializeField] private Behaviour[] componetns2; // all colliders and visuals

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
            foreach (Behaviour behaviour in componetns2)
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
            
            transform.position = Vector3.one * 1000;
            gameObject.SetActive(false);            
        }

        public void ReturnToPool() => _pool.ReturnObject(this);
    }
}