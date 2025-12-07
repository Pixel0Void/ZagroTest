using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ZagroTest.Core;
using ZagroTest.ExitSystem;

namespace ZagroTest.UI
{
    public class WinPanelUI : MonoBehaviour
    {
        [SerializeField] private GameObject WinPanelObj;
        [SerializeField] private TMP_Text totalScoreTxt;
        [SerializeField] private Button retryBtn;


        void OnEnable()
        {
            Door.OnPlayerTriggered += TogglePanel;
        }

        void OnDisable()
        {
            Door.OnPlayerTriggered -= TogglePanel;
        }

        private void Awake()
        {
            retryBtn.onClick.AddListener(OnRetryClicked);
        }

        private void TogglePanel()
        {
            WinPanelObj.SetActive(true);
            totalScoreTxt.text = GameManager.Instance.TotalScore.ToString();
        }

        private void OnRetryClicked()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(0);
        }

        private void OnDestroy()
        {
            retryBtn.onClick.RemoveAllListeners();
        }
    }
}