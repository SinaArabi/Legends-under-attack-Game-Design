using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header(" Elements ")]
    private Player player;

    [Header(" Settings ")]
    [SerializeField] private float moveSpeed;

    // Start is called before the first frame update
    void Start()
    {
        // Add a bit of variation in the move speed
        moveSpeed *= Random.Range(.9f, 1.1f);
    }

    public void StartMoving(Player player)
    {
        this.player = player;
    }

    public void FollowPlayer()
    {
        Vector3 direction = (player.transform.position - transform.position).normalized;
        Vector2 targetPosition = transform.position + direction * moveSpeed * Time.deltaTime;

        transform.position = targetPosition;
    }
}
