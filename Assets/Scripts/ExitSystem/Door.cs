using System;
using UnityEngine;
using ZagroTest.Core;

namespace ZagroTest.ExitSystem
{
    public class Door : MonoBehaviour
    {
        public static event Action OnPlayerTriggered;
        [SerializeField] private GameObject visual;
        private bool isOpen = false;

        void OnEnable()
        {
            GameManager.OnItemsCollected += Open;
        }

        void OnDisable()
        {
            GameManager.OnItemsCollected -= Open;
        }

        private void Start()
        {
            Close();
        }

        private void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Player") && isOpen)
            {
                OnPlayerTriggered?.Invoke();
                Time.timeScale = 0f;
            }
        }

        private void Open()
        {
            visual.SetActive(true);
            isOpen = true;
            SoundManager.Instance.PlaySFX(SFXType.DoorOpen);
        }

        private void Close()
        {
            visual.SetActive(false);
            isOpen = false;
        }
    }
}