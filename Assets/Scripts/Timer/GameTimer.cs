using System;
using TMPro;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    [Tooltip("In seconds")]
    [SerializeField] private float timeUntilEnd = 120;
    private float counter = 0;
    
    [SerializeField] private TextMeshProUGUI timerText;

    private void Update()
    {
        if(counter < timeUntilEnd)
            counter += Time.deltaTime;
        UpdateText();
        if (counter >= timeUntilEnd)
        {
            TimerEvents.TimesUp();
        }
    }

    private void UpdateText()
    {
        float remaining = timeUntilEnd - counter;
        timerText.text = $"{(int)remaining / 60}:{(int)remaining % 60}";
    }

    void ResetTimer()
    {
        counter = 0;
    }
}
