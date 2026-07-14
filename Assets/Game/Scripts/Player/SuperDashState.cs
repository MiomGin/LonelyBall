using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SuperDashState : PlayerState
{

    private float currentTime;  // 冲刺状态timer
    private float dashTime;     // 冲刺状态规定时长

    private ParticleSystem superDashParticles;
    //private Vector3 lastPos;
    //private Vector3 currentPos;
    public SuperDashState(PlayerController _player) : base(_player)
    {
        dashTime = _player.dashTime;

        superDashParticles = _player.superDashParticles;
        
    }

    public override void Enter()
    {
        if (player.direction == Vector2.zero)
        {
            player.direction = new Vector2(1, 0);
        }
        player.soundFX.PlayOneShot(player.dashSound);
        player.gameObject.layer = LayerMask.NameToLayer("PlayerSuperDashLayer");
        player.anim.SetTrigger("SuperDash");
        // 进入Dash状态，不可连续Dash,设置bool以有无敌帧
        player.canDash = false;
        player.canSuperDash = false;
        player.dashFrequency = 0;
        //player.isDash = true;
        // 初始化Dash状态速度
        player.currentSpeed = player.dashSpeed;
        // 初始化Dash状态Timer
        currentTime = 0f;

        if (player.superDashFrequency < player.maxSDFrequency)
        {
            player.superDashFrequency++;
        }
        if (player.superDashFrequency == player.maxSDFrequency && GameStateSystem.Instance.playerConfig.canAttack)
        {
            player.canAttack = true;
        }
        superDashParticles.Play();
        //currentPos = lastPos;
    }

    public override void Update()
    {
        // Timer开始计时
        currentTime = Mathf.Clamp(currentTime + Time.deltaTime, 0f, dashTime);

        float t = currentTime / dashTime;   // dash 进度

        // 以下哪个适用用哪个
        // 指数衰减 (开始衰减慢，后期迅速趋于0)
        //float dashCurrentSpeed = player.dashSpeed * Mathf.Exp(-3 * t);

        // S曲线缓降 (自然缓冲)
        player.currentSpeed = Mathf.SmoothStep(player.currentSpeed, player.moveSpeed, t);

        if (currentTime >= dashTime)
        {
            player.currentSpeed = player.moveSpeed;
            player.SwitchState(new IdleState(player));
        }

    }

    public override void FixedUpdate()
    {
        //float t = currentTime / dashTime;   // dash 进度

        //// 以下哪个适用用哪个
        //// 指数衰减 (开始衰减慢，后期迅速趋于0)
        ////float dashCurrentSpeed = player.dashSpeed * Mathf.Exp(-3 * t);

        //// S曲线缓降 (自然缓冲)
        //player.currentSpeed = Mathf.SmoothStep(player.currentSpeed, player.moveSpeed, t);

        //if(player.currentSpeed <= player.moveSpeed + 0.1f)
        //{
        //    player.currentSpeed = player.moveSpeed;
        //}

        // 幂函数衰减
        //float dashCurrentSpeed = player.dashSpeed * Mathf.Pow(1 - t, 3);
        player.rb.velocity = player.direction * player.currentSpeed;

        //player.transform.localPosition += player.direction * dashCurrentSpeed;
    }

    public override void Exit()
    {
        player.gameObject.layer = LayerMask.NameToLayer("PlayerDefaultLayer");
        player.anim.SetTrigger("Idle");
        //player.isDash = false;
        player.DashCD();
        superDashParticles.Stop();
    }
}
