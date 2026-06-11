using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Framework.DeliverSystem;
using Framework.Levels;
using Framework.Randomness;

namespace Environment.LevelGeneration
{
    public sealed class LevelCreator : MonoBehaviour
    {
        [SerializeField] private Boulder obstaclePrefab;
        [SerializeField] private int amountObstacles = 25;
        [SerializeField] private Rock rockPrefab;
        [SerializeField] private int amountRocks = 10;
        [SerializeField] private Vector2 spawnArea;
        [SerializeField] private float middleArea = 5;
        [SerializeField] private LayerMask rockObstacleMask;
        [SerializeField] private float rockCheckRadius = 0.3f;

        private Vector2 _spawnAreaX;
        private Vector2 _spawnAreaY;

        private readonly List<BoulderPoolObject> _boulders = new ();

        private void Awake()
        {
            transform.position = -(spawnArea / 2);
            _spawnAreaX = new (spawnArea.x, -spawnArea.x);
            _spawnAreaY = new (spawnArea.y, -spawnArea.y);
        }

        private void Start()
        {
            if (LevelHolder.Exist)
            {
                RandomSeedSystem.SetSeed(LevelHolder.Instance.IsEndless
                    ? LevelSeeds.GetEndlessSeed()
                    : LevelSeeds.GetSeed(LevelHolder.Instance.CurrentLevel));
                
                LevelData data = LevelHolder.Instance.LevelsData.GetLevelData();
                amountObstacles = data.boulderAmount;
                amountRocks = data.rockAmount;
            }
            
            SpawnRocks();
            //StartCoroutine(SpawnRocksAsync());
        }

        private void OnDisable()
        {
            SingletonPool.Instance.ReturnObjects(_boulders);
        }

        private void SpawnRocks()
        {
            for (int i = 0; i < amountObstacles; i++)
            {
                BoulderPoolObject b = SingletonPool.Instance.GetObject(RandomLocation(), Quaternion.identity, transform);
                _boulders.Add(b);
            }
        }
        
        private IEnumerator SpawnRocksAsync()
        {
            
            StartCoroutine(Boulder());
            Physics2D.SyncTransforms();
            yield return null;

            int spawned = 0;
            int attempts = 0;
            int maxAttempts = amountRocks * 20;

            while (spawned < amountRocks
                   && attempts < maxAttempts)
            {
                attempts++;
                Vector2 pos = RandomLocation();

                if (Physics2D.OverlapCircle(pos, rockCheckRadius, rockObstacleMask) != null)
                    continue;

                Instantiate(rockPrefab, pos, Quaternion.identity, transform);
                spawned++;
                yield return null;
            }
        }

        private IEnumerator Boulder()
        {
            int spawned = 0;
            int batch = 0;
            while (spawned < amountObstacles)
            {
                for (int i = 0; i < 20 && spawned < amountObstacles; i++, spawned++)
                {
                    Boulder boulder = Instantiate(obstaclePrefab, RandomLocation(), Quaternion.identity, transform);
                    boulder.gameObject.name = $"Boulder {batch} - {i}";
                }

                batch++;
                Physics2D.SyncTransforms();
                yield return null;
            }
        }

        private Vector2 RandomLocation()
        {
            Vector2 randomLocation = Vector2.zero;

            while (Mathf.Abs(randomLocation.x) < middleArea
                   && Mathf.Abs(randomLocation.y) < middleArea)
            {
                float randomX = RandomSeedSystem.GetRandomFloat(_spawnAreaX.x, _spawnAreaX.y);
                float randomY = RandomSeedSystem.GetRandomFloat(_spawnAreaY.x, _spawnAreaY.y);

                randomLocation = new(randomX, randomY);
            }
            
            return randomLocation;
        }
    }
}