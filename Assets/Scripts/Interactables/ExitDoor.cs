using UnityEngine;
using ShadowSwap.Core;
using ShadowSwap.Player;

namespace ShadowSwap.Interactables
{
    public class ExitDoor : MonoBehaviour
    {
        private bool _triggered;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_triggered) return;

            PhysicalBodyController physical = other.GetComponent<PhysicalBodyController>();
            if (physical == null || !physical.IsAlive)
                return;

            if (GameManager.Instance != null && GameManager.Instance.HasKeyCard)
            {
                _triggered = true;
                GameManager.Instance.WinLevel();
            }
        }
    }
}
