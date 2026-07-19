using UnityEngine;
using ShadowSwap.Core;
using ShadowSwap.Player;

namespace ShadowSwap.Interactables
{
    public class KeyCardPickup : MonoBehaviour
    {
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [SerializeField] private GameObject visual;
        [SerializeField] private GameObject promptIcon;

        private bool _collected;
        private bool _playerInRange;

        private void Awake()
        {
            if (promptIcon != null)
                promptIcon.SetActive(false);
        }

        private void Update()
        {
            if (_collected || !_playerInRange)
                return;

            if (GameManager.Instance != null && (GameManager.Instance.IsPaused || GameManager.Instance.IsGameOver))
                return;

            if (SceneLoader.Instance != null && SceneLoader.Instance.IsLoading)
                return;

            if (Input.GetKeyDown(interactKey))
                Collect();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_collected) return;

            PhysicalBodyController physical = other.GetComponent<PhysicalBodyController>();
            if (physical == null || !physical.IsAlive)
                return;

            _playerInRange = true;

            if (promptIcon != null)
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

        private void Collect()
        {
            _collected = true;
            GameManager.Instance?.CollectKeyCard();
            AudioManager.Instance?.PlayKeyCardPickup();

            if (visual != null)
                visual.SetActive(false);

            if (promptIcon != null)
                promptIcon.SetActive(false);

            GetComponent<Collider2D>().enabled = false;
        }
    }
}
