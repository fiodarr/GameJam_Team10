using System.Collections.Generic;
using UnityEngine;

public class PhotoEvaluator : MonoBehaviour
{
    private Dictionary<ThingType, int> photoRewards = new Dictionary<ThingType, int>()
    {
        { ThingType.Good , 100},
        { ThingType.Bad , -100}
    };

    private int neutralPenalty = -50;

    private long score = 0;

    void OnEnable()
    {
        NewsEvents.OnPhotoMade += EvaluatePhoto;
        NewsEvents.OnPhotoFailed += EvaluatePhoto;
    }
    
    void OnDisable()
    {
        NewsEvents.OnPhotoMade -= EvaluatePhoto;
        NewsEvents.OnPhotoFailed -= EvaluatePhoto;
    }

    private void EvaluatePhoto(ThingMeta thingType)
    {
        ScoreEvents.ScoreChanged(photoRewards[thingType.Type]);
        score += photoRewards[thingType.Type];
    }
    
    private void EvaluatePhoto()
    {
        ScoreEvents.ScoreChanged(neutralPenalty);
        score += neutralPenalty;
    }
}
