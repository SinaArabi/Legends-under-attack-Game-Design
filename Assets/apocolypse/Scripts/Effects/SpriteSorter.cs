using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SpriteSorter : MonoBehaviour
{
    [Header(" Settings ")]
    [Tooltip("If Null, will fallback to the parent")]
    [SerializeField] private Transform positionTransform;
    private int baseOrder;
    private SpriteRenderer sr;
    private float y;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        baseOrder = sr.sortingOrder;
    }

    void Update()
    {
        // x100 to take decimals into account
        y = transform.parent.position.y;

        if (positionTransform != null)
            y = positionTransform.position.y;

        sr.sortingOrder =  baseOrder - (int)(y * 10);
    }
}
