using System;
using UnityEngine;

public static class NewsEvents
{
    public static event Action<ThingMeta> OnPhotoMade;
    public static event Action OnPhotoFailed;
    
    public static void PhotoMade(ThingMeta meta)
    {
        OnPhotoMade?.Invoke(meta);
    }

    public static void PhotoFailed()
    {
        OnPhotoFailed?.Invoke();
    }
}
