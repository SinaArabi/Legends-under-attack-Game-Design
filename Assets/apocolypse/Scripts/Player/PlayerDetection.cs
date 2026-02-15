using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDetection : MonoBehaviour
{
    [Header(" Settings ")]
    [SerializeField] private float detectionRadius; 

    private void FixedUpdate()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, detectionRadius);

        foreach(Collider2D collider in colliders)
            if (collider.TryGetComponent(out ICollectable collectable))
                collectable.Collect(transform);        
    }
}