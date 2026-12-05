using UnityEngine;

[RequireComponent(typeof(Animator))]
public class FollowCamera : MonoBehaviour
{
    private static readonly int RightClick =
        Animator.StringToHash("RightClick");

    private Animator _cameraAnimator;

    private void Awake()
    {
        _cameraAnimator = GetComponent<Animator>();
    }

    private void Update()
    {
        _cameraAnimator.SetBool(
            RightClick,
            Input.GetMouseButton(1)
        );
    }
}