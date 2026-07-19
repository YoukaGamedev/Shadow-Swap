using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using ShadowSwap.Player;

namespace ShadowSwap.Effects
{
    [RequireComponent(typeof(Volume))]
    public class ScreenOverlayController : MonoBehaviour
    {
        [SerializeField] private float physicalSaturation = 10f;
        [SerializeField] private float shadowSaturation = -35f;
        [SerializeField] private Color physicalTint = new Color(0.55f, 0.75f, 1f);
        [SerializeField] private Color shadowTint = new Color(0.05f, 0.05f, 0.1f);
        [SerializeField] private float transitionSpeed = 3f;

        private Volume _volume;
        private ColorAdjustments _colorAdjustments;
        private float _targetSaturation;
        private Color _targetTint;

        private void Awake()
        {
            _volume = GetComponent<Volume>();
            _volume.profile.TryGet(out _colorAdjustments);
        }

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
            HandleSwap(ActiveBody.Physical);
        }

        private void HandleSwap(ActiveBody body)
        {
            bool isPhysical = body == ActiveBody.Physical;
            _targetSaturation = isPhysical ? physicalSaturation : shadowSaturation;
            _targetTint = isPhysical ? physicalTint : shadowTint;
        }

        private void Update()
        {
            if (_colorAdjustments == null)
                return;

            _colorAdjustments.saturation.value = Mathf.Lerp(_colorAdjustments.saturation.value, _targetSaturation, Time.deltaTime * transitionSpeed);
            _colorAdjustments.colorFilter.value = Color.Lerp(_colorAdjustments.colorFilter.value, _targetTint, Time.deltaTime * transitionSpeed);
        }
    }
}
