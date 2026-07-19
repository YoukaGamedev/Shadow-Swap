using UnityEngine;

namespace ShadowSwap.Player
{
    public class ShadowBodyController : PlayerMovement2D
    {
        [SerializeField] private float shadowAlpha = 0.55f;

        protected override void Awake()
        {
            base.Awake();

            if (spriteRenderer != null)
            {
                Color c = spriteRenderer.color;
                c.a = shadowAlpha;
                spriteRenderer.color = c;
            }
        }

        public bool CanEnterNarrowVent => true;
        public bool IsImmuneToHazards => true;
    }
}
