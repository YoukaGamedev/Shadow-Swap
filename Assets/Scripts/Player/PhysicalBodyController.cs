using UnityEngine;
using ShadowSwap.Core;

namespace ShadowSwap.Player
{
    public class PhysicalBodyController : PlayerMovement2D
    {
        [SerializeField] private LayerMask deadlyHazardLayer;
        [SerializeField] private LayerMask alarmLayer;

        public bool IsAlive { get; private set; } = true;

        public void Kill()
        {
            if (!IsAlive) return;

            IsAlive = false;
            SetControlled(false);
            AudioManager.Instance?.PlayPhysicalDeath();
            GameManager.Instance?.TriggerGameOver();
        }

        public void Revive(Vector3 position)
        {
            IsAlive = true;
            transform.position = position;
            rb.linearVelocity = Vector2.zero;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsAlive) return;

            int otherLayer = 1 << other.gameObject.layer;

            if ((otherLayer & deadlyHazardLayer) != 0)
            {
                Kill();
                return;
            }

            if ((otherLayer & alarmLayer) != 0)
            {
                Kill();
            }
        }
    }
}
