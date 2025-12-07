using TMPro;
using UnityEngine;
using ZagroTest.Collectable;
using ZagroTest.Core;

namespace ZagroTest.UI
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text itemText;

        private void OnEnable()
        {
            GameManager.OnItemCollected += UpdateUI;
        }

        private void OnDisable()
        {
            GameManager.OnItemCollected -= UpdateUI;
        }

        private void UpdateUI(ICollectable item)
        {
            scoreText.text = "Score: " + GameManager.Instance.TotalScore;
            itemText.text = "Last: " + item.ItemName;
        }
    }
}