using UnityEngine;
using System;

namespace ShadowSwap.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public event Action OnGameOver;
        public event Action OnLevelWin;
        public event Action OnKeyCardCollected;

        [SerializeField] private float restartFadeDelay = 0.75f;

        public bool HasKeyCard { get; private set; }
        public bool IsPaused { get; private set; }
        public bool IsGameOver { get; private set; }

        private Vector3 _physicalCheckpoint;
        private Vector3 _shadowCheckpoint;
        private bool _hasCheckpoint;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void RegisterCheckpoint(Vector3 physicalPos, Vector3 shadowPos)
        {
            _physicalCheckpoint = physicalPos;
            _shadowCheckpoint = shadowPos;
            _hasCheckpoint = true;
        }

        public bool TryGetCheckpoint(out Vector3 physicalPos, out Vector3 shadowPos)
        {
            physicalPos = _physicalCheckpoint;
            shadowPos = _shadowCheckpoint;
            return _hasCheckpoint;
        }

        public void CollectKeyCard()
        {
            HasKeyCard = true;
            OnKeyCardCollected?.Invoke();
        }

        public void ResetProgress()
        {
            HasKeyCard = false;
            _hasCheckpoint = false;
            IsGameOver = false;
        }

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
        }

        public void WinLevel()
        {
            if (IsGameOver) return;
            OnLevelWin?.Invoke();
        }

        public void TriggerGameOver()
        {
            if (IsGameOver) return;
            IsGameOver = true;
            OnGameOver?.Invoke();
            Invoke(nameof(RestartCurrentLevel), restartFadeDelay);
        }

        private void RestartCurrentLevel()
        {
            IsGameOver = false;
            SceneLoader.Instance.ReloadCurrentScene();
        }
    }
}
