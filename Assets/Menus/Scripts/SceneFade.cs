using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFade : MonoBehaviour
{
    private string destination;

    public void Begin(string sceneName)
    {
        var overlay = Instantiate(this);
        overlay.destination = sceneName;
        DontDestroyOnLoad(overlay.gameObject);
    }

    // Animation event at full black. Hold here until the new scene is ready.
    public void LoadDestination()
    {
        var animator = GetComponent<Animator>();
        animator.speed = 0;
        SceneManager.LoadSceneAsync(destination).completed += _ => animator.speed = 1;
    }

    public void FinishFade() => Destroy(gameObject);
}
