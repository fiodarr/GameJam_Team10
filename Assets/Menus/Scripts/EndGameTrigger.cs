using UnityEngine;

public class EndGameTrigger : MonoBehaviour
{
    [SerializeField] private SceneFade fade;

    public static int Total;

    private void Awake() => Total = 0;

    private void OnEnable()
    {
        ScoreEvents.OnScoreChanged += AddScore;
        TimerEvents.onTimesUp += FinishRound;
    }

    private void OnDisable()
    {
        ScoreEvents.OnScoreChanged -= AddScore;
        TimerEvents.onTimesUp -= FinishRound;
    }

    private void AddScore(int change) => Total += change;

    private void FinishRound()
    {
        enabled = false;
        fade.Begin("EndGame");
    }
}