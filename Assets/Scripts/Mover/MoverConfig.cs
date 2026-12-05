using UnityEngine;

[CreateAssetMenu(fileName = "MoverConfig", menuName = "Scriptable Objects/MoverConfig")]
public class MoverConfig : ScriptableObject
{
    [Min(0f)] public float moveSpeedX = 1f;
    public float moveSpeedY = 0f;
    public float rotationSpeed = 0f;
}
