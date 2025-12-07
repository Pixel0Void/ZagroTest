using UnityEngine;
using ZagroTest.Core;

namespace ZagroTest.Collectable
{
    public class CollectableFactory : MonoBehaviour
    {
        [SerializeField] private GameConfig config;

        private void Start()
        {
            for (int i = 0; i < config.ItemsToSpawn; i++)
            {
                SpawnRandom();
            }
        }

        public void SpawnRandom()
        {
            if (config.spawnableTypes.Count == 0)
            {
                Debug.LogWarning("No collectable types configured!");
                return;
            }

            var randomType = config.spawnableTypes[
                Random.Range(0, config.spawnableTypes.Count)
            ];

            Vector2 spawnPos = FindValidPosition();
            var item = CollectablePool.Instance.Get(randomType);
            item.transform.position = spawnPos;
        }

        private Vector2 FindValidPosition()
        {
            float minDist = config.minSpawnDistance;
            int attempts = config.maxSpawnAttempts;

            for (int i = 0; i < attempts; i++)
            {
                Vector2 candidate = new Vector2(
                    Random.Range(config.SpawnMin.x, config.SpawnMax.x),
                    Random.Range(config.SpawnMin.y, config.SpawnMax.y)
                );

                if (IsPositionValid(candidate, minDist))
                {
                    return candidate;
                }
            }

            return new Vector2(
                Random.Range(config.SpawnMin.x, config.SpawnMax.x),
                Random.Range(config.SpawnMin.y, config.SpawnMax.y)
            );
        }


        private bool IsPositionValid(Vector2 candidate, float minDistance)
        {
            foreach (var active in CollectablePool.Instance.ActiveItems)
            {
                float dist = Vector2.Distance(active.transform.position, candidate);
                if (dist < minDistance)
                    return false;
            }

            return true;
        }
    }
}