using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class ExitConfirmation : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private GameObject menuEventSystem;

    private static ExitConfirmation instance;
    public static bool IsOpen => instance != null && instance.group.blocksRaycasts;

    private void Awake()
    {
        if (instance != null)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += SelectEventSystem;
    }

    private void SelectEventSystem(Scene scene, LoadSceneMode mode)
    {
        menuEventSystem.SetActive(false);
        menuEventSystem.SetActive(EventSystem.current == null);
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;

        if (!group.blocksRaycasts)
        {
            group.blocksRaycasts = true;
            animator.SetTrigger("Show");
        }
        else
            Close();
    }

    public void FinishOpening() => group.interactable = true;

    public void Close()
    {
        if (!group.interactable) return;
        group.interactable = false;
        animator.SetTrigger("Hide");
    }

    public void FinishClosing() => group.blocksRaycasts = false;

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnDestroy()
    {
        if (instance != this) return;
        SceneManager.sceneLoaded -= SelectEventSystem;
        instance = null;
    }
}
