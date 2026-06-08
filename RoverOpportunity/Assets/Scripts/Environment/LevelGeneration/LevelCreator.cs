using System;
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

        private Vector2 _spawnAreaX;
        private Vector2 _spawnAreaY;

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
        }

        private void SpawnRocks()
        {
            for (int i = 0; i < amountObstacles; i++)
            {
                Boulder obstacle = Instantiate(obstaclePrefab, transform);
                obstacle.transform.position = RandomLocation();
            }
            
            Physics2D.SyncTransforms();
            
            for (int i = 0; i < amountRocks; i++)
            {
                Rock rock = Instantiate(rockPrefab, transform);
                rock.transform.position = RandomLocation();

                if (rock.CheckSpawnLocation())
                    continue;
                
                Destroy(rock.gameObject);
                i--;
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