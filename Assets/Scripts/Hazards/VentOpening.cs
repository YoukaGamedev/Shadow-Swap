using UnityEngine;
using ShadowSwap.Player;

namespace ShadowSwap.Hazards
{
    // Put this on each of the two opening GameObjects of a NarrowVent
    // (each needs its own trigger Collider2D). It just forwards shadow
    // enter/exit events to the parent NarrowVent, which decides direction.
    [RequireComponent(typeof(Collider2D))]
    public class VentOpening : MonoBehaviour
    {
        [SerializeField] private GameObject promptIcon;

        private NarrowVent _vent;

        public void Init(NarrowVent vent)
        {
            _vent = vent;
        }

        public void SetPromptVisible(bool visible)
        {
            if (promptIcon != null)
                promptIcon.SetActive(visible);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            ShadowBodyController shadow = other.GetComponent<ShadowBodyController>();
            if (shadow == null || _vent == null)
                return;

            _vent.OnShadowEnter(this, shadow);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            ShadowBodyController shadow = other.GetComponent<ShadowBodyController>();
            if (shadow == null || _vent == null)
                return;

            _vent.OnShadowExit(this, shadow);
        }
    }
}