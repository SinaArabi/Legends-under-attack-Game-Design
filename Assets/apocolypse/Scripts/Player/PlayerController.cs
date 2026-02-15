using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour, IPlayerStatsDependency
{
    [Header(" Elements ")]
    [SerializeField] private MobileJoystick joystick;
    private Rigidbody2D rig;

    [Header(" Settings ")]
    [SerializeField] private float baseMoveSpeed;
    private float moveSpeed;
    
    private void Awake()    => rig = GetComponent<Rigidbody2D>();
    private void Update()   => Move();
    private void Move()     => rig.velocity = joystick.GetMoveVector() * moveSpeed * Time.deltaTime;

    public void UpdateStats(PlayerStatsManager playerStatsManager)
    {
        float _moveSpeedPercent = playerStatsManager.GetStatValue(Stat.MoveSpeed) / 100;
        moveSpeed = baseMoveSpeed * (1 + _moveSpeedPercent);
    }
}