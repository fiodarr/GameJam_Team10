using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class CameraTool : MonoBehaviour
{
    private BoxCollider2D _cameraCollider;
    private Rigidbody2D _rigidbody2D;
    private SpriteRenderer spriteRenderer;
    
    private Vector2 _mouseWorldPosition;
    [SerializeField]
    private float _zoomRatio = 1.5f;
    
    private List<BoxCollider2D> _enteringColliders =  new List<BoxCollider2D>();
    
    private Dictionary<ThingType, float> typeSquares = new Dictionary<ThingType, float>();
    private Dictionary<ThingType, List<Thing>> typeLists = new Dictionary<ThingType, List<Thing>>();
    
    void Awake()
    {
        _cameraCollider = GetComponent<BoxCollider2D>();
        _rigidbody2D = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.enabled = false;

        InitTypeContainers();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && Input.GetMouseButton(1))
        {
            //Debug.Log("click");
            TakePicture();
        }
        
        _mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        
        if (Input.GetMouseButtonDown(1))
        {
            /*
            Vector3 scale = _cameraCollider.transform.localScale;
            scale.x /= _zoomRatio;
            scale.y /= _zoomRatio;
            _cameraCollider.transform.localScale =  scale;
            */
            spriteRenderer.enabled = true;
        }
        if (Input.GetMouseButtonUp(1))
        {
            /*
            Vector3 scale = _cameraCollider.transform.localScale;
            scale.x *= _zoomRatio;
            scale.y *= _zoomRatio;
            _cameraCollider.transform.localScale =  scale;
            */
            spriteRenderer.enabled = false;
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
        PurgeTypeContainers();
        
        if (!_enteringColliders.Any())
        {
            Debug.Log("No Object in the Picture!");
            NewsEvents.PhotoFailed();
            return;
        }
        
        foreach (var boxCollider2D in _enteringColliders)
        {
            if (boxCollider2D.TryGetComponent(out Thing thing))
            {
                if (IsInside(_cameraCollider, boxCollider2D) || thing.GetMetaData().Type == ThingType.Bad)
                {
                    ThingMeta meta = thing.GetMetaData();
                    typeSquares[meta.Type]++;
                    typeLists[meta.Type].Add(thing);
                }
                
                ThingMeta meta = thing.GetMetaData();
                typeSquares[meta.Type]++;
                if(meta.Type == ThingType.Bad)
                    typeSquares[meta.Type] += 1000;
                typeLists[meta.Type].Add(thing);
            }
        }
        
        ThingType biggestOccurancies = typeSquares.OrderByDescending(x => x.Value).First().Key;
        if (typeLists[biggestOccurancies].Count == 0)
        {
            Debug.Log("No Object in the Picture!");
            return;
        }
        int idx = Random.Range(0, typeLists[biggestOccurancies].Count);
        Thing caughtThing = typeLists[biggestOccurancies][idx];
        Debug.Log($"Made Photo of: {caughtThing.GetMetaData().Type} {caughtThing.GetMetaData().Name}");
        NewsEvents.PhotoMade(caughtThing.GetMetaData());
    }

    private void InitTypeContainers()
    {
        typeSquares.Add(ThingType.Good, 0);
        typeSquares.Add(ThingType.Bad, 0);
        typeLists.Add(ThingType.Good, new List<Thing>());
        typeLists.Add(ThingType.Bad, new List<Thing>());
    }

    private void PurgeTypeContainers()
    {
        foreach(ThingType type in typeSquares.Keys.ToArray())
            typeSquares[type] = 0;
        foreach (ThingType type in typeLists.Keys.ToArray())
            typeLists[type].Clear();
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
