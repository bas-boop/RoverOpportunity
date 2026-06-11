using System.Collections.Generic;
using UnityEngine;

using Framework;
using Framework.ObjectPooling;

namespace Environment.LevelGeneration
{
    public sealed class SingletonPool : Singleton<SingletonPool>
    {
        [SerializeField] private BoulderPool pool;

        public BoulderPoolObject GetObject(
            Vector3 position,
            Quaternion rotation,
            Transform targetParent) =>
            pool.GetObject(position, rotation, targetParent);

        public List<BoulderPoolObject> GetObjects(int amount,
            Vector3 position,
            Quaternion rotation,
            Transform targetParent) =>
            pool.GetObjects(amount, position, rotation, targetParent);

        public void ReturnObject(BoulderPoolObject obj) => pool.ReturnObject(obj);

        public void ReturnObjects(List<BoulderPoolObject> objs) => pool.ReturnObjects(objs);

        public void ResetPool() => pool.ResetPool();
    }
}