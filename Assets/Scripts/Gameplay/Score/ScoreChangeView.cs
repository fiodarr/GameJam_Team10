using System.Collections;
using TMPro;
using UnityEngine;

public class ScoreChangeView : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;
    private Coroutine hideCoroutine;
    
    void OnEnable()
    {
        ScoreEvents.OnScoreChanged += Show;
    }

    void OnDisable()
    {
        ScoreEvents.OnScoreChanged -= Show;
    }

    void Show(int delta)
    {
        scoreText.color = Color.green;
        if(delta < 0)
            scoreText.color = Color.red;
        scoreText.text = $"{delta}$";
        if(hideCoroutine != null)
            StopCoroutine(Hide());
        hideCoroutine = StartCoroutine(Hide());
    }

    private IEnumerator Hide()
    {
        yield return new WaitForSeconds(5f);
        scoreText.text = string.Empty;
    }
}
