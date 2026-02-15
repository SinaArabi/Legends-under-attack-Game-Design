using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public abstract class DroppableCurrency : MonoBehaviour, ICollectable
{
    private bool collected;

    private void OnEnable()
    {
        collected = false;
    }

    public void Collect(Transform player)
    {
        if (collected)
            return;

        collected = true;

        StartCoroutine(MoveTowardsPlayer(player));
    }

    IEnumerator MoveTowardsPlayer(Transform player)
    {
        float timer = 0;
        Vector2 initialPos = transform.position;

        while (timer < 1)
        {
            transform.position = Vector3.Lerp(initialPos, player.position, timer);

            timer += Time.deltaTime;
            yield return null;
        }

        // collect
        Collected();
    }

    protected abstract void Collected();
}
