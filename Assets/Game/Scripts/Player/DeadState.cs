using UnityEngine;

public class DeadState : PlayerState
{
    private float currentTime;  // 进入Dead状态Timer
    private float deadIntoTime; // 进入Dead状态缓冲时间

    private float slowScale;            // 慢动作倍率
    private float slowCurrentTime;      // 慢动作计时器
    private float slowTime;             // 慢动作持续时间

    private bool isSlow;
    //private bool doneDeadParticles;              // 已播放DeadParticles

    private float originalFixedDeltaTime;

    //private ParticleSystem deadParticles;
    public DeadState(PlayerController _player) : base(_player)
    {
        deadIntoTime = _player.deadIntoTime;
        slowTime = _player.slowTime;
        slowScale = _player.slowScale;
        //deadParticles = _player.deadParticles;
    }

    public override void Enter()
    {
        //GameStateSystem.Instance.phaseCompleted = true;
        GameStateSystem.Instance.levelFailed = true;

        originalFixedDeltaTime = Time.fixedDeltaTime;
        currentTime = 0f;
        slowCurrentTime = 0f;

        Time.timeScale = slowScale;
        Time.fixedDeltaTime = originalFixedDeltaTime * Time.timeScale;
        // 触发死亡逻辑
        // 可能有死亡动画之类的
        //GameStateSystem.Instance.state = GameStateSystem.GameStates.END;

        isSlow = true;
        //doneDeadParticles = false;
    }

    public override void Update()
    {
        currentTime = Mathf.Clamp(currentTime + Time.deltaTime, 0f, deadIntoTime);
        
        slowCurrentTime = Mathf.Clamp(slowCurrentTime + Time.unscaledDeltaTime, 0f, slowTime);
        if (isSlow)
        {
            if (slowCurrentTime >= slowTime)
            {
                ResetTimeScale();
            }
        }

        /*
         * 已迁移到PlayerController.cs

        float delay = deadParticles.main.duration + deadParticles.main.startLifetime.constantMax;
        if (!doneDeadParticles && currentTime >= 0.15f)
        {
            if (currentTime >= 0.15f + delay)
            {
                deadParticles.Stop();
                //player.gameObject.SetActive(false);
                doneDeadParticles = true;
                return;
            }
            deadParticles.Play();
            player.sr.enabled = false;
        }

        */
    }

    public override void FixedUpdate()
    {
        float t = currentTime / deadIntoTime;
        
        player.currentSpeed = Mathf.SmoothStep(player.currentSpeed, 0f, t);
        if(player.currentSpeed < 0.1f)
        {
            player.currentSpeed = 0;
        }
        
        player.rb.velocity = player.direction * player.currentSpeed;
    }

    private void ResetTimeScale()
    {
        Time.timeScale = 1f;
        Time.fixedDeltaTime = originalFixedDeltaTime;
        isSlow = false;
    }
}
