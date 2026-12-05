using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CameraTool : MonoBehaviour
{
    private BoxCollider2D _cameraCollider;
    private Rigidbody2D _rigidbody2D;
    private Vector2 _mouseWorldPosition;
    [SerializeField]
    private float _zoomRatio = 1.5f;
    
    private List<BoxCollider2D> _enteringColliders =  new List<BoxCollider2D>();
    
    void Awake()
    {
        _cameraCollider = GetComponent<BoxCollider2D>();
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            //Debug.Log("click");
            TakePicture();
        }
        
        _mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (Input.GetMouseButtonDown(1))
        {
            Vector3 scale = _cameraCollider.transform.localScale;
            scale.x /= _zoomRatio;
            scale.y /= _zoomRatio;
            _cameraCollider.transform.localScale =  scale;
        }
        if (Input.GetMouseButtonUp(1))
        {
            Vector3 scale = _cameraCollider.transform.localScale;
            scale.x *= _zoomRatio;
            scale.y *= _zoomRatio;
            _cameraCollider.transform.localScale =  scale;
        }
    }

    void FixedUpdate()
    {
        _rigidbody2D.MovePosition(_mouseWorldPosition);
    }
    
    bool IsInside (BoxCollider2D enterableCollider, BoxCollider2D enteringCollider)
    {
        Bounds enterableBounds = enterableCollider.bounds;
        Bounds enteringBounds = enteringCollider.bounds;

        Vector2 center = enteringBounds.center;
        Vector2 extents = enteringBounds.extents;
        Vector2[] enteringVerticles = new Vector2[4];

        enteringVerticles[0] = new Vector2 (center.x + extents.x, center.y + extents.y);
        enteringVerticles[1] = new Vector2 (center.x - extents.x, center.y + extents.y);
        enteringVerticles[2] = new Vector2 (center.x + extents.x, center.y - extents.y);
        enteringVerticles[3] = new Vector2 (center.x - extents.x, center.y - extents.y);

        foreach(Vector2 verticle in enteringVerticles)
        {
            if(!enterableBounds.Contains(verticle))
            {
                return false;
            }
        }
        return true;
    }

    private void TakePicture()
    {
        if (!_enteringColliders.Any())
        {
            Debug.Log("No Object in the Picture!");
            return;
        }
        foreach (var boxCollider2D in _enteringColliders)
        {
            if (boxCollider2D.gameObject.tag == "Bad")
            {
                Debug.Log("Bad Object: " + boxCollider2D.name);
                continue;
            }
            if (IsInside(_cameraCollider, boxCollider2D))
            {
                Debug.Log("Good Object: " + boxCollider2D.name);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other is BoxCollider2D otherBoxCollider &&
            !_enteringColliders.Contains(otherBoxCollider))
        {
            _enteringColliders.Add(otherBoxCollider);
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other is BoxCollider2D otherBoxCollider)
        {
            _enteringColliders.Remove(otherBoxCollider);
        }
    }
}
