using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ZagroTest.ExitSystem;

namespace ZagroTest.UI
{
    public class WinPanelUI : MonoBehaviour
    {
        [SerializeField] private GameObject WinPanelObj;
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
            WinPanelObj.SetActive(!WinPanelObj.activeInHierarchy);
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