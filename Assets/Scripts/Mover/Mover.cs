using System;
using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] private MoverConfig moverConfig;
    
    Rigidbody2D _rb;
    private float speed;
    private float rotation;
    private float horizontalDirection;
    
    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        speed = moverConfig.moveSpeed;
        rotation = moverConfig.rotationSpeed;
        horizontalDirection = transform.lossyScale.x < 0f ? 1f : -1f;
    }

    void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(
            speed * horizontalDirection,
            _rb.linearVelocity.y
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
