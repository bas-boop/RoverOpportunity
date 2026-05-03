using UnityEngine;

using Framework.DeliverSystem;
using Framework.Extensions;

namespace Environment
{
    public sealed class LevelCreator : MonoBehaviour
    {
        [SerializeField] private ObstacleRock obstaclePrefab;
        [SerializeField] private int amountObstacles = 25;
        [SerializeField] private Rock rockPrefab;
        [SerializeField] private int amountRocks = 10;
        [SerializeField] private Vector2 spawnArea;
        [SerializeField] private float middleArea;
        
        private Vector2 _spawnAreaX;
        private Vector2 _spawnAreaY;

        private void Awake()
        {
            transform.position = -(spawnArea / 2);
            _spawnAreaX = new (spawnArea.x, -spawnArea.x);
            _spawnAreaY = new (spawnArea.y, -spawnArea.y);
            
            SpawnRocks();
        }

        private void SpawnRocks()
        {
            for (int i = 0; i < amountObstacles; i++)
            {
                ObstacleRock obstacle = Instantiate(obstaclePrefab, transform);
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
            randomLocation.Randomize(_spawnAreaX, _spawnAreaY);
            
            
            
            return randomLocation;
        }
    }
}