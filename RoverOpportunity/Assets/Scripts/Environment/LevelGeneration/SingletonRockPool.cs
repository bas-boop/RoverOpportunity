using System.Collections.Generic;
using UnityEngine;

using Framework;

namespace Environment.LevelGeneration
{
    public sealed class SingletonRockPool : Singleton<SingletonRockPool>
    {
        [SerializeField] private RockPool pool;

        public RockPoolObject GetObject(
            Vector3 position,
            Quaternion rotation,
            Transform targetParent) =>
            pool.GetObject(position, rotation, targetParent);

        public List<RockPoolObject> GetObjects(int amount,
            Vector3 position,
            Quaternion rotation,
            Transform targetParent) =>
            pool.GetObjects(amount, position, rotation, targetParent);

        public void ReturnObject(RockPoolObject obj) => pool.ReturnObject(obj);

        public void ReturnObjects(List<RockPoolObject> objs) => pool.ReturnObjects(objs);

        public void ResetPool() => pool.ResetPool();
    }
}