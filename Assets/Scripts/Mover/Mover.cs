using System;
using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] private MoverConfig moverConfig;
    
    Rigidbody2D _rb;
    private float speedX;
    private float speedY;
    private float rotation;
    private float horizontalDirection;
    
    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        speedX = moverConfig.moveSpeedX;
        speedY = moverConfig.moveSpeedY;
        rotation = moverConfig.rotationSpeed;
        horizontalDirection = transform.lossyScale.x < 0f ? 1f : -1f;
    }

    void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(
            speedX * horizontalDirection,
            speedY
        );
        
        _rb.angularVelocity = rotation;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.tag == "CameraBounds")
        {
            Destroy(gameObject);
        }
    }
}
