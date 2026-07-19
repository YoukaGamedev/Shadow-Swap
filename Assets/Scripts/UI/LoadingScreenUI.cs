using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ShadowSwap.UI
{
    // Lives inside the dedicated "LoadingScene" (loaded additively by SceneLoader).
    public class LoadingScreenUI : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Image progressFill;
        [SerializeField] private TMP_Text progressLabel;

        private void Awake()
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
                canvasGroup.blocksRaycasts = true;
            }

            SetProgress(0f);
        }

        public void Show()
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
                canvasGroup.blocksRaycasts = true;
            }

            SetProgress(0f);
        }

        public void Hide()
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                canvasGroup.blocksRaycasts = false;
            }
        }

        public void SetProgress(float value)
        {
            float clamped = Mathf.Clamp01(value);

            if (progressFill != null)
                progressFill.fillAmount = clamped;

            if (progressLabel != null)
                progressLabel.text = Mathf.RoundToInt(clamped * 100f) + "%";
        }
    }
}
