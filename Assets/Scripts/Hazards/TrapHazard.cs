using UnityEngine;
using ShadowSwap.Player;

namespace ShadowSwap.Hazards
{
    public class TrapHazard : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            PhysicalBodyController physical = other.GetComponent<PhysicalBodyController>();
            if (physical != null && physical.IsAlive)
                physical.Kill();
        }
    }
}
