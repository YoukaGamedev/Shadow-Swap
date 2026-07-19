using UnityEngine;
using System.Collections;
using ShadowSwap.Core;

namespace ShadowSwap.Interactables
{
    public class HeavyDoor : MonoBehaviour
    {
        [SerializeField] private Vector3 openOffset = new Vector3(0f, 3f, 0f);
        [SerializeField] private float openDuration = 0.6f;

        private Vector3 _closedPosition;
        private Collider2D _collider;
        private bool _isOpen;

        private void Awake()
        {
            _closedPosition = transform.position;
            _collider = GetComponent<Collider2D>();
        }

        public void Open()
        {
            if (_isOpen) return;

            _isOpen = true;
            AudioManager.Instance?.PlayPhysicalDoor();
            AudioManager.Instance?.PlayDoorOpen();

            if (_collider != null)
                _collider.enabled = false;

            StopAllCoroutines();
            StartCoroutine(MoveRoutine(_closedPosition + openOffset));
        }

        public void Close()
        {
            if (!_isOpen) return;

            _isOpen = false;

            if (_collider != null)
                _collider.enabled = true;

            StopAllCoroutines();
            StartCoroutine(MoveRoutine(_closedPosition));
        }

        private IEnumerator MoveRoutine(Vector3 target)
        {
            Vector3 start = transform.position;
            float elapsed = 0f;

            while (elapsed < openDuration)
            {
                elapsed += Time.deltaTime;
                transform.position = Vector3.Lerp(start, target, elapsed / openDuration);
                yield return null;
            }

            transform.position = target;
        }
    }
}
