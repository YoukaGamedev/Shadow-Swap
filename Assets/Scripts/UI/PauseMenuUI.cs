using UnityEngine;
using ShadowSwap.Core;

namespace ShadowSwap.UI
{
    public class PauseMenuUI : MonoBehaviour
    {
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private KeyCode pauseKey = KeyCode.Escape;
        [SerializeField] private string mainMenuSceneName = "MainMenu";

        // Tracked independently from pausePanel.activeSelf. Relying on the panel's
        // active state as the source of truth silently breaks toggling if the
        // reference isn't wired up in the Inspector (activeSelf is always false,
        // so the old code's "!pausePanel.activeSelf" check could never flip on).
        private bool _isPaused;

        private void Awake()
        {
            _isPaused = false;

            if (pausePanel != null)
                pausePanel.SetActive(false);
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
                return;

            // Don't let Escape fire mid scene-transition (would desync the panel
            // with the scene that's about to be replaced).
            if (SceneLoader.Instance != null && SceneLoader.Instance.IsLoading)
                return;

            if (Input.GetKeyDown(pauseKey))
                TogglePause();
        }

        public void TogglePause()
        {
            SetPaused(!_isPaused);
        }

        private void SetPaused(bool paused)
        {
            _isPaused = paused;

            if (pausePanel != null)
                pausePanel.SetActive(paused);

            GameManager.Instance?.SetPaused(paused);
        }

        public void OnResumePressed()
        {
            SetPaused(false);
        }

        public void OnRestartPressed()
        {
            SetPaused(false);
            SceneLoader.Instance.ReloadCurrentScene();
        }

        public void OnQuitToMenuPressed()
        {
            SetPaused(false);
            SceneLoader.Instance.LoadScene(mainMenuSceneName);
        }
    }
}
