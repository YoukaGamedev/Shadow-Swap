using UnityEngine;
using ShadowSwap.Player;

namespace ShadowSwap.Core
{
    public class LevelFlowController : MonoBehaviour
    {
        [SerializeField] private string nextSceneName;
        [SerializeField] private bool isLastLevel;
        [SerializeField] private string mainMenuSceneName = "MainMenu";

        private void OnEnable()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnLevelWin += HandleWin;
        }

        private void OnDisable()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnLevelWin -= HandleWin;
        }

        private void Start()
        {
            GameManager.Instance?.ResetProgress();
            CharacterSwapController.Instance?.RegisterCheckpoint();
        }

        private void HandleWin()
        {
            string target = isLastLevel ? mainMenuSceneName : nextSceneName;
            SceneLoader.Instance.LoadScene(target);
        }
    }
}
