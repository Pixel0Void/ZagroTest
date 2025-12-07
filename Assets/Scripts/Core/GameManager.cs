using System;
using UnityEngine;
using ZagroTest.Collectable;

namespace ZagroTest.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public static event Action<ICollectable, int> OnItemCollected;
        public static event Action OnItemsCollected;
        public int TotalScore { get; private set; }
        public int ItemsCollected { get; private set; }

        [SerializeField] private GameConfig config;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void AddItem(ICollectable item)
        {
            TotalScore += item.Score;
            ItemsCollected++;

            OnItemCollected?.Invoke(item, ItemsCollected);
            if(ItemsCollected >= config.ItemsToSpawn)
            {
                OnItemsCollected?.Invoke();
                Debug.Log("Items Collected!");
            }
        }
    }
}