using UnityEngine;
using ShadowSwap.Player;

namespace ShadowSwap.Interactables
{
    public class CheckpointZone : MonoBehaviour
    {
        private bool _triggered;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_triggered) return;

            if (other.GetComponent<PhysicalBodyController>() != null)
            {
                _triggered = true;
                CharacterSwapController.Instance?.RegisterCheckpoint();
            }
        }
    }
}
