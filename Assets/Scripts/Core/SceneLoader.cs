using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

namespace ShadowSwap.Core
{
    public class SceneLoader : MonoBehaviour
    {
        public static SceneLoader Instance { get; private set; }

        [Tooltip("Name of a dedicated loading scene (added to Build Settings) that is loaded additively while the target scene loads in the background. Leave empty to fall back to the inline loadingScreen overlay instead.")]
        [SerializeField] private string loadingSceneName = "LoadingScene";

        [Tooltip("Optional fallback overlay used only when loadingSceneName is empty, or as an initial reference before the loading scene provides its own LoadingScreenUI.")]
        [SerializeField] private ShadowSwap.UI.LoadingScreenUI loadingScreen;
        [SerializeField] private ShadowSwap.Effects.SceneTransitionController transition;
        [SerializeField] private float minimumLoadTime = 0.5f;

        private string _currentSceneName;

        public bool IsLoading { get; private set; }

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

        private void Start()
        {
            _currentSceneName = SceneManager.GetActiveScene().name;
        }

        public void LoadScene(string sceneName)
        {
            if (IsLoading) return;
            StartCoroutine(LoadRoutine(sceneName));
        }

        public void ReloadCurrentScene()
        {
            if (IsLoading) return;
            StartCoroutine(LoadRoutine(_currentSceneName));
        }

        private IEnumerator LoadRoutine(string sceneName)
        {
            IsLoading = true;

            if (transition != null)
                yield return transition.FadeOut();

            ShadowSwap.UI.LoadingScreenUI activeLoadingScreen = loadingScreen;
            bool usingDedicatedLoadingScene = !string.IsNullOrEmpty(loadingSceneName);

            if (usingDedicatedLoadingScene)
            {
                // Bring in the dedicated loading scene additively so it has its own
                // canvas/UI independent from whatever scene we're leaving.
                AsyncOperation loadingSceneOp = SceneManager.LoadSceneAsync(loadingSceneName, LoadSceneMode.Additive);
                yield return loadingSceneOp;

                activeLoadingScreen = Object.FindFirstObjectByType<ShadowSwap.UI.LoadingScreenUI>();
            }

            activeLoadingScreen?.Show();

            float startTime = Time.unscaledTime;

            // LoadSceneMode.Single automatically unloads every currently loaded scene
            // (both the gameplay scene we're leaving AND the additive loading scene)
            // once activation happens, so no manual cleanup is needed afterward.
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            op.allowSceneActivation = false;

            while (op.progress < 0.9f)
            {
                activeLoadingScreen?.SetProgress(op.progress / 0.9f);
                yield return null;
            }

            while (Time.unscaledTime - startTime < minimumLoadTime)
                yield return null;

            activeLoadingScreen?.SetProgress(1f);
            op.allowSceneActivation = true;

            while (!op.isDone)
                yield return null;

            _currentSceneName = sceneName;

            if (!usingDedicatedLoadingScene)
                activeLoadingScreen?.Hide();

            if (transition != null)
                yield return transition.FadeIn();

            IsLoading = false;
        }
    }
}
