using UnityEngine;

public class NewsPaperPopup : MonoBehaviour
{
    public static NewsPaperPopup Instance { get; private set; }

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        Instance = this;

        NewsEvents.OnPhotoMade += PopUp;
    }

    private void PopUp(ThingMeta meta)
    {
        
    }
}
