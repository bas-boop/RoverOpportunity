using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

using Framework.DeliverSystem;
using Framework.Levels;
using Framework.Randomness;

namespace Environment.LevelGeneration
{
    public sealed class LevelCreator : MonoBehaviour
    {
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
        private readonly List<RockPoolObject> _rocks = new ();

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
            
            Debug.Log($"First RNG value: {RandomSeedSystem.GetRandomFloat(0, 1)}");
            SpawnBoulders();
        }

        private void OnDisable()
        {
            SingletonBoulderPool.Instance.ReturnObjects(_boulders);
            SingletonRockPool.Instance.ReturnObjects(_rocks);
            _boulders.Clear();
            _rocks.Clear();
            Physics2D.SyncTransforms();
        }

        private readonly List<Vector2> _placedBoulderPositions = new();

        private void SpawnBoulders()
        {
            _placedBoulderPositions.Clear();
    
            for (int i = 0; i < amountObstacles; i++)
            {
                Vector2 pos = RandomLocation();
                BoulderPoolObject b = SingletonBoulderPool.Instance.GetObject(pos, Quaternion.identity, transform);
                _boulders.Add(b);
                _placedBoulderPositions.Add(pos);
            }
    
            SpawnRocks();
        }

        private void SpawnRocks()
        {
            int j = 0;
            
            for (int i = 0; i < amountRocks; i++)
            {
                j++;
                Vector2 ranpos = RandomLocation();

                if (CheckSpawnLocation(ranpos))
                {
                    RockPoolObject r = SingletonRockPool.Instance.GetObject(ranpos, Quaternion.identity, transform);
                    _rocks.Add(r);
                    Physics2D.SyncTransforms();
                    continue;
                }
                
                //Debug.Log("des");
                i--;
            }

            Debug.Log(j);
        }
        
        private bool CheckSpawnLocation(Vector2 pos)
        {
            return _placedBoulderPositions.All(boulderPos => !(Vector2.Distance(pos, boulderPos) < rockCheckRadius + 1));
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
            
            //Debug.Log($"RANDOM {randomLocation}");
            return randomLocation;
        }
    }
}