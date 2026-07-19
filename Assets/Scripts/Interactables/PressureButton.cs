using UnityEngine;
using UnityEngine.Events;
using ShadowSwap.Core;
using ShadowSwap.Player;

namespace ShadowSwap.Interactables
{
    public class PressureButton : MonoBehaviour
    {
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [SerializeField] private bool staysActivated = true;
        [SerializeField] private Sprite pressedSprite;
        [SerializeField] private Sprite idleSprite;
        [SerializeField] private GameObject promptIcon;
        public UnityEvent onActivated;
        public UnityEvent onDeactivated;

        private SpriteRenderer _renderer;
        private bool _isActive;
        private int _contactCount;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();

            if (promptIcon != null)
                promptIcon.SetActive(false);
        }

        private void Update()
        {
            if (_contactCount <= 0)
                return;

            if (staysActivated && _isActive)
                return;

            if (GameManager.Instance != null && (GameManager.Instance.IsPaused || GameManager.Instance.IsGameOver))
                return;

            if (SceneLoader.Instance != null && SceneLoader.Instance.IsLoading)
                return;

            if (!Input.GetKeyDown(interactKey))
                return;

            if (!_isActive)
                Activate();
            else if (!staysActivated)
                Deactivate();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            PhysicalBodyController physical = other.GetComponent<PhysicalBodyController>();
            if (physical == null || !physical.IsAlive)
                return;

            _contactCount++;

            if (promptIcon != null && !(staysActivated && _isActive))
                promptIcon.SetActive(true);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            PhysicalBodyController physical = other.GetComponent<PhysicalBodyController>();
            if (physical == null)
                return;

            _contactCount = Mathf.Max(0, _contactCount - 1);

            if (_contactCount == 0)
            {
                if (promptIcon != null)
                    promptIcon.SetActive(false);

                if (!staysActivated && _isActive)
                    Deactivate();
            }
        }

        private void Activate()
        {
            _isActive = true;
            if (_renderer != null && pressedSprite != null)
                _renderer.sprite = pressedSprite;

            if (promptIcon != null && staysActivated)
                promptIcon.SetActive(false);

            AudioManager.Instance?.PlayPhysicalButton();
            onActivated?.Invoke();
        }

        private void Deactivate()
        {
            _isActive = false;
            if (_renderer != null && idleSprite != null)
                _renderer.sprite = idleSprite;

            if (promptIcon != null && _contactCount > 0)
                promptIcon.SetActive(true);

            onDeactivated?.Invoke();
        }
    }
}
