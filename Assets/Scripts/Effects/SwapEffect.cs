using UnityEngine;
using System.Collections;

namespace ShadowSwap.Effects
{
    public class SwapEffect : MonoBehaviour
    {
        [SerializeField] private ParticleSystem swapParticles;
        [SerializeField] private Camera targetCamera;
        [SerializeField] private float shakeMagnitude = 0.08f;
        [SerializeField] private float shakeDuration = 0.15f;

        public void PlaySwapEffect(Vector3 worldPosition)
        {
            if (swapParticles != null)
            {
                swapParticles.transform.position = worldPosition;
                swapParticles.Play();
            }

            if (targetCamera != null)
            {
                StopAllCoroutines();
                StartCoroutine(ShakeRoutine());
            }
        }

        private IEnumerator ShakeRoutine()
        {
            Vector3 originalPos = targetCamera.transform.localPosition;
            float elapsed = 0f;

            while (elapsed < shakeDuration)
            {
                elapsed += Time.deltaTime;
                Vector2 offset = Random.insideUnitCircle * shakeMagnitude;
                targetCamera.transform.localPosition = originalPos + new Vector3(offset.x, offset.y, 0f);
                yield return null;
            }

            targetCamera.transform.localPosition = originalPos;
        }
    }
}
