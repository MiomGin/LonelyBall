using System.Runtime.InteropServices;
using UnityEngine;

// PlayerState 派生类 移动状态
public class MoveState : PlayerState
{
    private float currentTime;      // 从Idle到Move缓入Timer
    private float idleToMoveTime;   // 从Idle到Move缓入规定时长

    // Move状态粒子效果
    private ParticleSystem moveParticles;
    private ParticleSystem.ShapeModule shape;
    public MoveState(PlayerController _player) : base(_player)
    {
        idleToMoveTime = _player.idleToMoveTime;
        
        moveParticles = _player.moveParticles;
        shape = moveParticles.shape;
    }

    public override void Enter()
    {
        //player.currentSpeed = player.moveSpeed;
        currentTime = 0f;
        moveParticles.Play();
    }

    public override void Update()
    {
        currentTime = Mathf.Clamp(currentTime + Time.deltaTime, 0f, idleToMoveTime);
        float t = currentTime / idleToMoveTime;
        player.currentSpeed = Mathf.SmoothStep(player.currentSpeed, player.moveSpeed, t);
        if (player.currentSpeed >= player.moveSpeed - 0.1f)
        {
            player.currentSpeed = player.moveSpeed;
        }

        if (player.moveInput == Vector2.zero)
        {
            player.SwitchState(new IdleState(player));
        }
        else
        {
            // 记录玩家最新输入，以用于规定玩家未按方向键时Dash方向
            player.direction = player.moveInput.normalized;
        }
    }

    public override void FixedUpdate()
    {
        // 从Idle状态进入到Move状态时缓入
        
        player.rb.velocity = player.direction * player.currentSpeed;


        // 移动粒子相对Player的偏移
        // 这部分代码适用于粒子挂载在Player子物体时的情况
        Vector3 offset = -player.direction * 0.3f;  // Vector3可以由Vector2向量赋值
        //moveParticles.transform.localPosition = offset;
        shape.position = offset;
    }

    public override void Exit()
    {
        //player.rb.linearVelocity = Vector2.zero;
        moveParticles.Stop();
    }
}
