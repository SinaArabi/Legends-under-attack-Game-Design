using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Candy : DroppableCurrency
{
    [Header(" Actions ")]
    public static Action<GameObject> onCollected;

    protected override void Collected()
    {
        onCollected?.Invoke(gameObject);
    }
}
