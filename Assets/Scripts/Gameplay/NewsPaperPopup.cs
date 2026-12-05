using FMODUnity;
using UnityEngine;

public class NewsPaperPopup : MonoBehaviour
{
    public static NewsPaperPopup Instance { get; private set; }
    [SerializeField] private Camera renderCamera;
    [SerializeField] private RenderTexture cameraRender;
    private NewsPaperPopupView view;
    [SerializeField] private EventReference printSound;

    [SerializeField] private ThingMeta emptyPhoto;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
        view = NewsPaperPopupView.Instance;
    }

    void OnEnable()
    {
        NewsEvents.OnPhotoMade += PopUp;
        NewsEvents.OnPhotoFailed += Nothingburger;
    }

    void OnDisable()
    {
        NewsEvents.OnPhotoMade -= PopUp;
        NewsEvents.OnPhotoFailed -= Nothingburger;
    }

    private void PopUp(ThingMeta meta)
    {
        Sprite sprite = GetSpriteFromRender();
        view.Show(sprite, meta);
        RuntimeManager.PlayOneShot(printSound);
    }

    private void Nothingburger()
    {
        PopUp(emptyPhoto);
    }

    private Sprite GetSpriteFromRender()
    {
        renderCamera.Render(); 
        RenderTexture active = RenderTexture.active;
        RenderTexture.active = cameraRender;
        
        Texture2D texture = new Texture2D(cameraRender.width, cameraRender.height, TextureFormat.RGBA32, false, !cameraRender.sRGB);
        texture.ReadPixels(new Rect(0, 0, cameraRender.width, cameraRender.height), 0, 0);
        texture.Apply();
        
        RenderTexture.active = active;
        
        return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
    }
}
