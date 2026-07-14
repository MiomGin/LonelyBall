using System.Runtime.CompilerServices;
using UnityEngine;

public class IdleState : PlayerState
{
    private float currentTime;      // 从Move到Idle缓入Timer
    private float moveToIdleTime;   // 从Move到Idle缓入规定时长
    public IdleState(PlayerController _player) : base(_player)
    {
        moveToIdleTime = _player.moveToIdleTime;
    }

    public override void Enter()
    {
        currentTime = 0f;
    }

    public override void Update()
    {
        currentTime = Mathf.Clamp(currentTime + Time.deltaTime, 0f, moveToIdleTime);
        float t = currentTime / moveToIdleTime;
        player.currentSpeed = Mathf.SmoothStep(player.currentSpeed, 0f, t);
        if (player.currentSpeed <= 0.1f)
        {
            player.currentSpeed = 0f;
        }

        if (player.moveInput != Vector2.zero)
        {
            player.SwitchState(new MoveState(player));
        }
        
        
    }

    public override void FixedUpdate()
    {
        // 从Move进入Idle状态缓入
        
        player.rb.velocity = player.direction * player.currentSpeed;
    }

    public override void Exit()
    {
        
    }
}
