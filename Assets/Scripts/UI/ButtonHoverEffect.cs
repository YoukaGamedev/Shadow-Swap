using UnityEngine;
using UnityEngine.EventSystems;

namespace ShadowSwap.UI
{
    [RequireComponent(typeof(RectTransform))]
    public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private float hoverScale = 1.08f;
        [SerializeField] private float pressedScale = 0.95f;
        [SerializeField] private float transitionSpeed = 12f;

        private RectTransform _rect;
        private Vector3 _baseScale;
        private Vector3 _targetScale;

        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
            _baseScale = _rect.localScale;
            _targetScale = _baseScale;
        }

        private void Update()
        {
            _rect.localScale = Vector3.Lerp(_rect.localScale, _targetScale, Time.unscaledDeltaTime * transitionSpeed);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _targetScale = _baseScale * hoverScale;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _targetScale = _baseScale;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _targetScale = _baseScale * pressedScale;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _targetScale = _baseScale * hoverScale;
        }
    }
}
