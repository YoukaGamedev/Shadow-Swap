using UnityEngine;
using ShadowSwap.Core;
using ShadowSwap.Player;

namespace ShadowSwap.Interactables
{
    public class LockedDoor : MonoBehaviour
    {
        [SerializeField] private GameObject doorVisual;
        private Collider2D _collider;
        private bool _isOpen;

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_isOpen) return;

            PhysicalBodyController physical = other.GetComponent<PhysicalBodyController>();
            if (physical == null || !physical.IsAlive)
                return;

            if (GameManager.Instance != null && GameManager.Instance.HasKeyCard)
                Open();
        }

        private void Open()
        {
            _isOpen = true;

            if (_collider != null)
                _collider.enabled = false;

            if (doorVisual != null)
                doorVisual.SetActive(false);

            AudioManager.Instance?.PlayPhysicalDoor();
            AudioManager.Instance?.PlayDoorOpen();
        }
    }
}
