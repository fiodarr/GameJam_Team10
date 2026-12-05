using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewsPaperPopupView : MonoBehaviour
{
    [SerializeField] private GameObject view;
    [SerializeField] private Image capture;
    [SerializeField] private TextMeshProUGUI headline;
    [SerializeField] private TextMeshProUGUI description;
    
    public static NewsPaperPopupView Instance { get; private set; }
    
    private Coroutine showCoroutine;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void Show(Sprite sprite, ThingMeta meta)
    {
        UpdateSprite(sprite);
        UpdateText(meta);
        view.SetActive(true);
        if(showCoroutine != null)
            StopCoroutine(showCoroutine);
        showCoroutine = StartCoroutine(Close());
    }

    private void UpdateSprite(Sprite sprite)
    {
        if (capture.sprite != null)
        {
            Destroy(capture.sprite.texture);
            Destroy(capture.sprite);
        }

        capture.sprite = sprite;
    }

    private void UpdateText(ThingMeta meta)
    {
        headline.text = meta.Name;
        description.text = meta.Description;
    }

    private IEnumerator Close()
    {
        yield return new WaitForSeconds(3f);
        view.SetActive(false);
    }
}
