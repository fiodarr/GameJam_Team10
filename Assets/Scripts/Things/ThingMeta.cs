using UnityEngine;

[CreateAssetMenu(fileName = "ThingMeta", menuName = "Scriptable Objects/ThingMeta")]
public class ThingMeta : ScriptableObject
{
    public string Name;
    public string Description;
    public ThingType Type;
}
