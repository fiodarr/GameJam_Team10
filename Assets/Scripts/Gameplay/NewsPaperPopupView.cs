using System;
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
    [SerializeField] private float startingVelocity = 15f;
    [SerializeField] private float acceleration = -0.15f;
    [SerializeField] private float velocityEndpoint = 3f;
    private Vector3 startingPosition;
    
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
        startingPosition = transform.position;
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

    private IEnumerator SlideIn()
    {
        float velocity = startingVelocity,
            time = 0f;
        while (velocity > 0f)
        {
            time += Time.deltaTime;
            velocity -= (float)Math.Pow(Math.E, -time * acceleration) - velocityEndpoint;
            transform.Translate(0, velocity * Time.deltaTime, 0);
            yield return null;
        }
        StartCoroutine(Close());
    }

    private IEnumerator Close()
    {
        yield return new WaitForSeconds(3f);
        view.SetActive(false);
        transform.position = startingPosition;
    }
}
