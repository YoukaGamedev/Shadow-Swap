using UnityEngine;

namespace ShadowSwap.Core
{
    public static class PhysicsLayerSetup
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Configure()
        {
            // NOTE: ShadowBody vs VentWall is intentionally NOT auto-ignored anymore.
            // Narrow vents now require the player to press E (see NarrowVent.cs),
            // which temporarily disables that specific vent's blocker collider
            // instead of making shadow pass through every VentWall globally.

            int shadowLayer = LayerMask.NameToLayer("ShadowBody");
            int physicalLayer = LayerMask.NameToLayer("PhysicalBody");
            int hazardLayer = LayerMask.NameToLayer("Hazard");

            if (shadowLayer >= 0 && hazardLayer >= 0)
                Physics2D.IgnoreLayerCollision(shadowLayer, hazardLayer, true);
        }
    }
}
