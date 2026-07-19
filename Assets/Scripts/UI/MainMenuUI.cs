using UnityEngine;
using ShadowSwap.Core;

namespace ShadowSwap.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField] private string firstLevelSceneName = "Level1";

        public void OnStartPressed()
        {
            SceneLoader.Instance.LoadScene(firstLevelSceneName);
        }

        public void OnQuitPressed()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
