using UnityEngine;
using ZagroTest.Core;

namespace ZagroTest.Collectable
{
    public abstract class CollectableBase : MonoBehaviour, ICollectable
    {
        [SerializeField] protected CollectableType type;
        public CollectableType Type => type;
        
        [SerializeField] protected string itemName;
        public string ItemName => itemName;

        [SerializeField] protected int score;
        public int Score => score;


        protected bool collected = false;

        protected virtual void OnEnable()
        {
            collected = false;
        }

        private void OnTriggerEnter2D(Collider2D col)
        {
            if (!col.CompareTag("Player")) return;
            if (collected) return;

            collected = true;
            Collect();
        }

        public void Collect()
        {
            GameManager.Instance.AddItem(this);
            CollectablePool.Instance.Return(type, this);
            SoundManager.Instance.PlaySFX(SFXType.Collect);
        }
    }
}