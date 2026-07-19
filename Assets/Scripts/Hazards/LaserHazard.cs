using UnityEngine;
using UnityEngine.Events;
using ShadowSwap.Core;
using ShadowSwap.Player;

namespace ShadowSwap.Hazards
{
    public class LaserHazard : MonoBehaviour
    {
        [SerializeField] private Vector2 direction = Vector2.right;
        [SerializeField] private float maxDistance = 15f;
        [SerializeField] private LayerMask hitLayers;
        [SerializeField] private LineRenderer lineRenderer;
        [SerializeField] private bool isEnabled = true;
        public UnityEvent onShadowPassThrough;

        private bool _shadowInBeamLastFrame;

        public void SetEnabled(bool enabled)
        {
            isEnabled = enabled;

            if (lineRenderer != null)
                lineRenderer.enabled = enabled;
        }

        public void Disable()
        {
            SetEnabled(false);
        }

        private void Update()
        {
            if (!isEnabled)
                return;

            Vector2 origin = transform.position;
            Vector2 dir = direction.normalized;

            RaycastHit2D[] hits = Physics2D.RaycastAll(origin, dir, maxDistance, hitLayers);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            Vector2 endPoint = origin + dir * maxDistance;
            bool shadowInBeam = false;

            foreach (RaycastHit2D hit in hits)
            {
                PhysicalBodyController physical = hit.collider.GetComponent<PhysicalBodyController>();
                if (physical != null && physical.IsAlive)
                {
                    physical.Kill();
                    endPoint = hit.point;
                    break;
                }

                ShadowBodyController shadow = hit.collider.GetComponent<ShadowBodyController>();
                if (shadow != null)
                {
                    shadowInBeam = true;
                    continue;
                }

                if (!hit.collider.isTrigger)
                {
                    endPoint = hit.point;
                    break;
                }
            }

            if (shadowInBeam && !_shadowInBeamLastFrame)
            {
                AudioManager.Instance?.PlayLaserHit();
                onShadowPassThrough?.Invoke();
            }

            _shadowInBeamLastFrame = shadowInBeam;

            if (lineRenderer != null)
            {
                lineRenderer.SetPosition(0, origin);
                lineRenderer.SetPosition(1, endPoint);
            }
        }
    }
}
