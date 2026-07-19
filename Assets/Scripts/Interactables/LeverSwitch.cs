using UnityEngine;
using UnityEngine.Events;
using ShadowSwap.Core;
using ShadowSwap.Player;

namespace ShadowSwap.Interactables
{
    public class LeverSwitch : MonoBehaviour
    {
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [SerializeField] private GameObject promptIcon;
        public UnityEvent onActivated;

        private bool _playerInRange;
        private bool _activated;

        private void Awake()
        {
            if (promptIcon != null)
                promptIcon.SetActive(false);
        }

        private void Update()
        {
            if (_activated || !_playerInRange)
                return;

            if (GameManager.Instance != null && (GameManager.Instance.IsPaused || GameManager.Instance.IsGameOver))
                return;

            if (SceneLoader.Instance != null && SceneLoader.Instance.IsLoading)
                return;

            if (Input.GetKeyDown(interactKey))
                Activate();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<PhysicalBodyController>() == null)
                return;

            _playerInRange = true;

            if (promptIcon != null && !_activated)
                promptIcon.SetActive(true);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.GetComponent<PhysicalBodyController>() == null)
                return;

            _playerInRange = false;

            if (promptIcon != null)
                promptIcon.SetActive(false);
        }

        private void Activate()
        {
            _activated = true;

            if (promptIcon != null)
                promptIcon.SetActive(false);

            AudioManager.Instance?.PlayPhysicalMetal();
            onActivated?.Invoke();
        }
    }
}
