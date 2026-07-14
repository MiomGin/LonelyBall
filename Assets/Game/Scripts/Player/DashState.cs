using UnityEngine;

public class DashState : PlayerState
{
    private float currentTime;  // 冲刺状态timer
    //private float currentDistance;
    private float dashTime;     // 冲刺状态规定时长
    //private float dashDistance;
    //private Vector3 lastPos;
    //private Vector3 currentPos;

    private ParticleSystem dashParticles;

    public DashState(PlayerController _player) : base(_player)
    {
        dashTime = _player.dashTime;
        //dashDistance = _player.dashDistance;

        dashParticles = _player.dashParticles;
        //lastPos = _player.transform.position;
        
    }

    public override void Enter()
    {
        if (player.direction == Vector2.zero)
        {
            player.direction = new Vector2(1, 0);
        }
        player.soundFX.PlayOneShot(player.dashSound);
        player.gameObject.layer = LayerMask.NameToLayer("PlayerDashLayer");
        // 进入Dash状态，不可连续Dash,设置bool以有无敌帧
        player.canDash = false;
        //player.isDash = true;
        // 初始化Dash状态速度
        player.currentSpeed = player.dashSpeed;
        // 初始化Dash状态Timer
        //currentDistance = 0f;
        currentTime = 0f;
        // Dash状态次数增加
        if(player.dashFrequency < player.maxDashFrequency)
        {
            player.dashFrequency++;
        }
        if(player.dashFrequency == player.maxDashFrequency && GameStateSystem.Instance.playerConfig.canSuperDash)
        {
            player.canSuperDash = true;
        }
        dashParticles.Play();
        //currentPos = lastPos;

    }

    public override void Update()
    {
        currentTime += Time.deltaTime;

        RaycastHit2D hit = Physics2D.Raycast(player.transform.position, player.direction, 5f, LayerMask.GetMask("WallCanThrough"));
        if (hit.collider != null && hit.distance < 0.5f)
        {
            player.OnDashCollision(hit);
        }
        //// Timer开始计时
        //currentDistance = Mathf.Clamp(currentTime + Time.deltaTime, 0f, dashTime);
        float t = currentTime / dashTime;   // dash 进度

        // 以下哪个适用用哪个
        // 指数衰减 (开始衰减慢，后期迅速趋于0)
        //float dashCurrentSpeed = player.dashSpeed * Mathf.Exp(-3 * t);

        // S曲线缓降 (自然缓冲)
        player.currentSpeed = Mathf.SmoothStep(player.currentSpeed, player.moveSpeed, t);
        
        
        if (currentTime >= dashTime)
        {
            player.currentSpeed = 0f;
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
        //player.isDash = false;
        player.DashCD();
        dashParticles.Stop();
    }

    
}
