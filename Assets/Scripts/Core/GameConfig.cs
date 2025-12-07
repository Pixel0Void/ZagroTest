using System.Collections.Generic;
using UnityEngine;
using ZagroTest.Collectable;

namespace ZagroTest.Core
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Game/GameConfig")]
    public class GameConfig : ScriptableObject
    {
        [Header("Player")]
        public float PlayerSpeed = 5f;

        [Header("Items")]
        public int ItemsToSpawn = 10;
        public Vector2 SpawnMin = new Vector2(-5, -5);
        public Vector2 SpawnMax = new Vector2(5, 5);

        public float minSpawnDistance = 1.5f;
        public int maxSpawnAttempts = 15;

        public List<CollectableType> spawnableTypes;
    }
}