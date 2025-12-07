using TMPro;
using UnityEngine;
using ZagroTest.Collectable;
using ZagroTest.Core;

namespace ZagroTest.UI
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text lastItemText;
        [SerializeField] private TMP_Text CollecteditemsCountText;

        private void OnEnable()
        {
            GameManager.OnItemCollected += UpdateUI;
        }

        private void OnDisable()
        {
            GameManager.OnItemCollected -= UpdateUI;
        }

        private void UpdateUI(ICollectable item, int itemsCollected)
        {
            scoreText.text = "Score: " + GameManager.Instance.TotalScore;
            lastItemText.text = "Last: " + item.ItemName;
            CollecteditemsCountText.text = "Items Collected: " + itemsCollected;
        }
    }
}