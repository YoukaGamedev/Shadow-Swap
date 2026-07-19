using UnityEngine;
using System.Collections;

namespace ShadowSwap.Effects
{
    public class SceneTransitionController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup fadeGroup;
        [SerializeField] private float fadeDuration = 0.4f;

        private void Awake()
        {
            if (fadeGroup != null)
                fadeGroup.alpha = 0f;
        }

        public IEnumerator FadeOut()
        {
            yield return FadeTo(1f);
        }

        public IEnumerator FadeIn()
        {
            yield return FadeTo(0f);
        }

        private IEnumerator FadeTo(float target)
        {
            if (fadeGroup == null)
                yield break;

            float start = fadeGroup.alpha;
            float elapsed = 0f;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                fadeGroup.alpha = Mathf.Lerp(start, target, elapsed / fadeDuration);
                yield return null;
            }

            fadeGroup.alpha = target;
        }
    }
}
