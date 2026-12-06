using System;
using UnityEngine;

public static class TimerEvents
{
    public static Action onTimesUp;

    public static void TimesUp()
    {
        onTimesUp?.Invoke();
    }
}
