using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ZagroTest.Collectable
{
    public enum CollectableType
    {
        None,
        Coin,
        Gem,
        Key
    }

    [Serializable]
    public class CollectableEntry
    {
        public CollectableType type;
        public CollectableBase prefab;
    }

    public class CollectablePool : MonoBehaviour
    {
        public static CollectablePool Instance { get; private set; }

        [Header("Pool Settings")]
        [SerializeField] private int poolSize = 10;
        [SerializeField] private int resizeCount = 5;

        [Header("Collectable Prefabs")]
        [SerializeField] private List<CollectableEntry> items = new();

        private Dictionary<CollectableType, Queue<CollectableBase>> pool
            = new Dictionary<CollectableType, Queue<CollectableBase>>();

        private List<CollectableBase> activeItems = new();
        public IReadOnlyList<CollectableBase> ActiveItems => activeItems;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            CreatePool();
        }

        private void CreatePool()
        {
            foreach (var entry in items)
            {
                var type = entry.type;
                var prefab = entry.prefab;

                pool.Add(type, new Queue<CollectableBase>());

                for (int i = 0; i < poolSize; i++)
                {
                    var obj = Instantiate(prefab, transform);
                    obj.gameObject.SetActive(false);

                    pool[type].Enqueue(obj);
                }
            }
        }

        private void Resize(CollectableType type)
        {
            var prefab = items.First(i => i.type == type).prefab;

            for (int i = 0; i < resizeCount; i++)
            {
                var obj = Instantiate(prefab, transform);
                obj.gameObject.SetActive(false);

                pool[type].Enqueue(obj);
            }
        }

        public CollectableBase Get(CollectableType type)
        {
            if (pool[type].Count <= 0)
                Resize(type);

            var obj = pool[type].Dequeue();
            obj.gameObject.SetActive(true);

            activeItems.Add(obj);

            return obj;
        }

        public void Return(CollectableType type, CollectableBase obj)
        {
            obj.gameObject.SetActive(false);
            activeItems.Remove(obj);
            pool[type].Enqueue(obj);
        }
    }
}