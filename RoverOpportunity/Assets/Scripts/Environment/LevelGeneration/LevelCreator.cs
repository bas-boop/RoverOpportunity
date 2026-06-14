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

        private LevelHolder _levelHolderInstance;
        private Vector2 _spawnAreaY;
        private Vector2 _spawnAreaX;

        private readonly List<BoulderPoolObject> _boulders = new ();
        private readonly List<RockPoolObject> _rocks = new ();
        private readonly List<Vector2> _placedBoulderPositions = new();
        private readonly List<Vector2> _placedRockPositions = new();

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
                _levelHolderInstance = LevelHolder.Instance;
                
                RandomSeedSystem.SetSeed(_levelHolderInstance.IsEndless
                    ? LevelSeeds.GetEndlessSeed()
                    : LevelSeeds.GetSeed(_levelHolderInstance.CurrentLevel));
                
                LevelData data = _levelHolderInstance.LevelsData.GetLevelData();
                amountObstacles = data.boulderAmount;
                amountRocks = data.rockAmount;
            }
            
            GetRocksAndBoulders();
            PlaceBoulders();
            PlaceRocks();
        }

        private void OnDisable()
        {
            SingletonBoulderPool.Instance.ReturnObjects(_boulders);
            SingletonRockPool.Instance.ReturnObjects(_rocks);
            _boulders.Clear();
            _rocks.Clear();
            _placedBoulderPositions.Clear();
        }

        private void GetRocksAndBoulders()
        {
            for (int i = 0; i < amountObstacles; i++)
            {
                BoulderPoolObject b = SingletonBoulderPool.Instance.GetObject(Vector3.zero, Quaternion.identity, transform);
                _boulders.Add(b);
            }
            
            for (int i = 0; i < amountRocks; i++)
            {
                RockPoolObject r = SingletonRockPool.Instance.GetObject(Vector3.zero, Quaternion.identity, transform);
                _rocks.Add(r);
            }
            
            Physics2D.SyncTransforms();
        }

        private void PlaceBoulders()
        {
            foreach (BoulderPoolObject boulder in _boulders)
            {
                Vector2 pos = RandomLocation();
                boulder.transform.position = pos;
                _placedBoulderPositions.Add(pos);
            }
        }

        private void PlaceRocks()
        {
            if (_levelHolderInstance)
            {
                List<Vector2> rockPositions = _levelHolderInstance.GetLevelRockPositions(_levelHolderInstance.CurrentLevel);
                
                if (rockPositions is { Count: > 0 })
                {
                    for (int i = 0; i < _rocks.Count; i++)
                    {
                        RockPoolObject rock = _rocks[i];
                        rock.transform.position = rockPositions[i];
                    }

                    return;
                }
            }
            
            for (int i = 0; i < amountRocks; i++)
            {
                Vector2 pos = RandomLocation();

                if (CheckSpawnLocation(pos))
                {
                    _rocks[i].transform.position = pos;
                    _placedRockPositions.Add(pos);
                    continue;
                }
                
                i--;
            }
            
            LevelHolder.Instance.AddLevelRockPositions(LevelHolder.Instance.CurrentLevel, _placedRockPositions);
        }
        
        private bool CheckSpawnLocation(Vector2 pos)
        {
            return _placedBoulderPositions.All(boulderPos => !(Vector2.Distance(pos, boulderPos) < rockCheckRadius));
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