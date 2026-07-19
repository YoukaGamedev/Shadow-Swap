using UnityEngine;
using System;
using ShadowSwap.Core;

namespace ShadowSwap.Player
{
    public enum ActiveBody
    {
        Physical,
        Shadow
    }

    public class CharacterSwapController : MonoBehaviour
    {
        public static CharacterSwapController Instance { get; private set; }

        [SerializeField] private PhysicalBodyController physicalBody;
        [SerializeField] private ShadowBodyController shadowBody;
        [SerializeField] private KeyCode swapKey = KeyCode.Tab;
        [SerializeField] private ShadowSwap.Effects.SwapEffect swapEffect;

        public event Action<ActiveBody> OnSwap;

        public ActiveBody CurrentBody { get; private set; } = ActiveBody.Physical;
        public PhysicalBodyController PhysicalBody => physicalBody;
        public ShadowBodyController ShadowBody => shadowBody;

        public Transform ActiveTransform =>
            CurrentBody == ActiveBody.Physical ? physicalBody.transform : shadowBody.transform;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            SetActiveBody(ActiveBody.Physical);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        private void Update()
        {
            if (GameManager.Instance != null && (GameManager.Instance.IsPaused || GameManager.Instance.IsGameOver))
                return;

            if (SceneLoader.Instance != null && SceneLoader.Instance.IsLoading)
                return;

            if (Input.GetKeyDown(swapKey))
                Swap();
        }

        public void Swap()
        {
            if (!physicalBody.IsAlive)
                return;

            SetActiveBody(CurrentBody == ActiveBody.Physical ? ActiveBody.Shadow : ActiveBody.Physical);
        }

        private void SetActiveBody(ActiveBody body)
        {
            CurrentBody = body;

            bool isPhysical = body == ActiveBody.Physical;
            physicalBody.SetControlled(isPhysical);
            shadowBody.SetControlled(!isPhysical);

            if (isPhysical)
                AudioManager.Instance?.PlayPhysicalSwap();
            else
                AudioManager.Instance?.PlayShadowSwap();

            swapEffect?.PlaySwapEffect(ActiveTransform.position);

            OnSwap?.Invoke(CurrentBody);
        }

        public void RegisterCheckpoint()
        {
            GameManager.Instance?.RegisterCheckpoint(physicalBody.transform.position, shadowBody.transform.position);
        }

        public void RestoreCheckpoint()
        {
            if (GameManager.Instance != null && GameManager.Instance.TryGetCheckpoint(out Vector3 physicalPos, out Vector3 shadowPos))
            {
                physicalBody.Revive(physicalPos);
                shadowBody.transform.position = shadowPos;
                SetActiveBody(ActiveBody.Physical);
            }
        }
    }
}
