using UnityEngine;
using UnityEngine.UI;
using ShadowSwap.Player;

namespace ShadowSwap.UI
{
    public class CharacterAvatarUI : MonoBehaviour
    {
        [SerializeField] private Image avatarImage;
        [SerializeField] private Sprite physicalAvatarSprite;
        [SerializeField] private Sprite shadowAvatarSprite;
        [SerializeField] private RectTransform pulseTarget;
        [SerializeField] private float pulseScale = 1.15f;
        [SerializeField] private float pulseDuration = 0.2f;

        private void OnEnable()
        {
            if (CharacterSwapController.Instance != null)
                CharacterSwapController.Instance.OnSwap += HandleSwap;
        }

        private void OnDisable()
        {
            if (CharacterSwapController.Instance != null)
                CharacterSwapController.Instance.OnSwap -= HandleSwap;
        }

        private void Start()
        {
            if (CharacterSwapController.Instance != null)
                HandleSwap(CharacterSwapController.Instance.CurrentBody);
        }

        private void HandleSwap(ActiveBody body)
        {
            if (avatarImage != null)
                avatarImage.sprite = body == ActiveBody.Physical ? physicalAvatarSprite : shadowAvatarSprite;

            StopAllCoroutines();
            StartCoroutine(PulseRoutine());
        }

        private System.Collections.IEnumerator PulseRoutine()
        {
            if (pulseTarget == null)
                yield break;

            Vector3 baseScale = Vector3.one;
            Vector3 targetScale = baseScale * pulseScale;
            float elapsed = 0f;

            while (elapsed < pulseDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                pulseTarget.localScale = Vector3.Lerp(baseScale, targetScale, elapsed / pulseDuration);
                yield return null;
            }

            elapsed = 0f;

            while (elapsed < pulseDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                pulseTarget.localScale = Vector3.Lerp(targetScale, baseScale, elapsed / pulseDuration);
                yield return null;
            }

            pulseTarget.localScale = baseScale;
        }
    }
}
