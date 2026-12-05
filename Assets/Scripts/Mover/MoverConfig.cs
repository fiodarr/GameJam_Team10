using UnityEngine;

[CreateAssetMenu(fileName = "MoverConfig", menuName = "Scriptable Objects/MoverConfig")]
public class MoverConfig : ScriptableObject
{
    [Min(0f)] public float moveSpeed = 1f;
    public float rotationSpeed = 0f;
}
