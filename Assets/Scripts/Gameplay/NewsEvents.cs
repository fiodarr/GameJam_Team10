using System;
using UnityEngine;

public static class NewsEvents
{
    public static event Action<Thing> OnPhotoMade;
    
    public static void PhotoMade(Thing meta)
    {
        OnPhotoMade?.Invoke(meta);
    }
}
