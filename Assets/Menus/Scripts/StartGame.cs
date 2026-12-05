using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    public void LoadGameplay()
    {
#if UNITY_EDITOR
        const string scenePath = "Assets/Scenes/Test.unity";
        if (!Application.CanStreamedLevelBeLoaded(scenePath))
        {
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                scenePath, new LoadSceneParameters(LoadSceneMode.Single));
            return;
        }
#endif
        SceneManager.LoadScene("Test", LoadSceneMode.Single);
    }
}
