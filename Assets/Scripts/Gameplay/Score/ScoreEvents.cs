using System;
using UnityEngine;

public static class ScoreEvents
{
    public static Action<int> OnScoreChanged;

    public static void ScoreChanged(int score)
    {
        OnScoreChanged?.Invoke(score);
    }
}
