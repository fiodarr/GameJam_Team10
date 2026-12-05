using UnityEngine;

public class Thing : MonoBehaviour
{
    [SerializeField] private ThingMeta metaData;

    public ThingMeta GetMetaData()
    {
        return metaData;
    }
}
