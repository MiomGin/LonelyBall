using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using Unity.VisualScripting;

// 控制 Player 具体操作
public class PlayerController : MonoBehaviour
{
    public CinemachineCamera vCam;

    public SpriteRenderer sr;
    public Rigidbody2D rb;
    public Animator anim;
    public AudioSource soundFX;
    public AudioClip dashSound;
    public AudioClip collisionSound;
    public AudioClip deadSound;
    public AudioClip hurtSound;


    public float currentSpeed;      // 当前速度

    //public bool canDead;
    public float HP;
    public bool canHurt;

    #region StartStateThings
    public float startPosX;         // 小球初始位置横坐标
    public float startTime;         // 小球Start状态持续时长
    #endregion

    #region MoveStateThings
    public float moveSpeed;         // 移动速度
    public float moveToIdleTime;    // Move缓入Idle时长
    public float idleToMoveTime;    // Idle缓入Move时长
    #endregion

    #region DashStateThings
    public float dashSpeed;         // 冲刺速度
    public int dashFrequency;       // 冲刺累计次数
    public int superDashFrequency;  // 超冲累计次数

    public int maxDashFrequency;    // 冲刺累计最大次数, 此时canSuperDash = true;
    public int maxSDFrequency;      // 超冲累计最大次数

    public float dashTime;          // 冲刺状态时长
    //public float dashDistance;
    public float dashCD;            // 冲刺结束冷却
    public bool isDash;             // 处于冲刺状态
    public bool canDash = true;
    public bool canSuperDash = false;
    public bool canAttack = false;

    #region IfCanDash
    public void DashCD()
    {
        canDash = false;
        Invoke(nameof(DashReset), dashCD);
    }

    public void DashReset()
    {
        canDash = true;
    }

    
    #endregion

    #endregion

    #region DeadStateThings
    public float deadIntoTime;      // 进入Dead状态缓冲时长
    public float slowScale;         // 慢动作倍率
    public float slowTime;          // 慢动作持续时间

    #region HowToDead & DeadParticles

    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy") && HP > 0 && canHurt)
        {
            //if (collision.gameObject.name == "Square(Clone)")
            //{
            //    HP -= 1;
            //}
            //if(collision.gameObject.name == "TriangleBullet(Clone)")
            //{
            //    HP -= 0.5f;
            //}
            
            EnemyATK enemyATK = collision.GetComponent<EnemyATK>();
            HP -= enemyATK.ATK;
            canHurt = false;
            soundFX.PlayOneShot(hurtSound);
            anim.SetTrigger("Hurt");

            if (HP <= 0)
            {              
                SwitchState(new DeadState(this));
                StartCoroutine(FocusToPlayer());
                // 使用协程控制DeadParticles播放
                StartCoroutine(PlayDeadParticles(deadParticles));
            }
            
            
            
        }
        
    }

    public void CanHurtReset()
    {
        canHurt = true;
        //anim.SetTrigger("Idle");
    }

    public void IdleAnimReset()
    {
        anim.SetTrigger("Idle");
    }
    
    private IEnumerator HurtDuration()
    {
        yield return new WaitForSeconds(1);
    }

    private IEnumerator FocusToPlayer()
    {
        vCam.Follow = transform;
        vCam.Lens.OrthographicSize = 3.5f;
        yield return new WaitForSeconds(0.8f);
        
        vCam.Follow = null;
        Vector3 start = vCam.transform.position;
        Vector3 end = new Vector3(0, 0, -10);
        float duration = 1.5f;
        float currentTime = 0f;
        while (currentTime < duration)
        {
            currentTime += Time.deltaTime;
            float t = currentTime / duration;
            vCam.Lens.OrthographicSize = Mathf.Lerp(3.5f, 8f, t);
            vCam.transform.position = Vector3.Lerp(start, end, t);
            yield return null;
        }

        yield return new WaitForSeconds(1.5f);
        vCam.transform.position = end;
        vCam.Lens.OrthographicSize = 8f;
        //GameStateSystem.Instance.SetEndBallStart();

    }


    // 使用协程控制DeadParticles播放
    private IEnumerator PlayDeadParticles(ParticleSystem _deadParticles)
    {
        var main = _deadParticles.main;

        // 从播放到停止的delay时间为粒子Duration加粒子LifeTime (=粒子的实际播放时长)
        float delay = main.duration + main.startLifetime.constantMax;

        // 这里的0.15f为Dead后的延迟, 防止Dead时直接播放粒子有碍观感
        yield return new WaitForSeconds(0.15f);
        soundFX.PlayOneShot(deadSound);
        _deadParticles.Play();

        sr.enabled = false;
        gameObject.layer = LayerMask.NameToLayer("Dead");

        yield return new WaitForSeconds(delay);
        _deadParticles.Stop();
    }
    #endregion
    #endregion

    #region PlayerInput
    public Vector2 moveInput;       // 玩家输入
    public Vector2 direction;       // 记录玩家最新一次移动方向

    #region GetPlayerInput
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (context.started && canDash) // 记得加&& canDash
        {
            //Debug.Log("Dash");
            SwitchState(new DashState(this));
        }
    }

    public void OnSuperDash(InputAction.CallbackContext context)
    {
        if(context.started && canSuperDash && canDash)
        {
            //Debug.Log("SuperDash");
            SwitchState(new SuperDashState(this));
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.started && canAttack)
        {
            //Debug.Log("Attack");
            SwitchState(new AttackState(this));
        }
    }
    #endregion

    #endregion

    #region ParticleThings
    public ParticleSystem moveParticles;        // Move粒子系统
    public ParticleSystem dashParticles;        // Dash粒子系统
    public ParticleSystem superDashParticles;
    public ParticleSystem attackParticles;
    public ParticleSystem deadParticles;        // Dead粒子系统
    public ParticleSystem collisionParticles;   // 碰撞粒子系统


    #endregion

    private PlayerStateMachine stateMachine;
    private void Awake()
    {
        stateMachine = new PlayerStateMachine();
        vCam.Follow = null;
        vCam.transform.position = new Vector3(0, 0, -10);
        vCam.Lens.OrthographicSize = 9;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        
        stateMachine.Initialize(new StartState(this));
        moveParticles.Stop();   // 一开始Move粒子不活动
        dashParticles.Stop();
        deadParticles.Stop();


        
        // 使玩家当前速度为0，防止未初始化为null
        currentSpeed = 0;
        canDash = true;
        canHurt = true;
        dashFrequency = 0;
        maxDashFrequency = GameStateSystem.Instance.playerConfig.maxDashFrequency;
        maxSDFrequency = GameStateSystem.Instance.playerConfig.maxSDFrequency;
        canSuperDash = false;
        canAttack = false;
        //canDead = true;
        HP = GameStateSystem.Instance.playerConfig.HP;
    }

    // Update is called once per frame
    void Update()
    {
        stateMachine.Update();
        //OtherPlayerDead();
    }

    private void FixedUpdate()
    {
        stateMachine.FixedUpdate();
        
    }

    // 用于在如 MoveState 和 DashState 的进出函数，进行状态切换
    // 或 OnDash() , 获取到输入时进行切换
    public void SwitchState(PlayerState newState)
    {
        stateMachine.ChangeState(newState);
    }

    #region CollisionPhysics & CollisionParticles
    private void OnCollisionEnter2D(Collision2D collision)
    {
        soundFX.PlayOneShot(collisionSound);
        Vector2 contactPoint = collision.contacts[0].point;
        // 获取碰撞点法线方向
        Vector2 normalDirection = collision.contacts[0].normal;
        Vector2 reflectDirection = Vector2.Reflect(direction, normalDirection);
        direction = reflectDirection;
        // 设置粒子位置和朝向
        collisionParticles.transform.position = contactPoint;
        collisionParticles.transform.rotation = Quaternion.LookRotation(Vector3.forward, normalDirection);

        // 协程：播放完后停止
        StartCoroutine(PlayCollisionParticles(collisionParticles));
    }

    public void OnDashCollision(RaycastHit2D hit)
    {
        soundFX.PlayOneShot(collisionSound);
        // 获取碰撞点和法线方向
        Vector2 contactPoint = hit.point;
        Vector2 normalDirection = hit.normal;

        // 根据碰撞点和法线方向进行反射处理
        Vector2 reflectDirection = Vector2.Reflect(direction, normalDirection);
        direction = reflectDirection;

        // 设置粒子位置和朝向
        collisionParticles.transform.position = contactPoint;
        collisionParticles.transform.rotation = Quaternion.LookRotation(Vector3.forward, normalDirection);

        // 播放碰撞粒子效果
        StartCoroutine(PlayCollisionParticles(collisionParticles));
    }

    // 使用协程控制CollisionParticles播放
    private IEnumerator PlayCollisionParticles(ParticleSystem _collisionParticles)
    {
        var main = _collisionParticles.main;
        float delay = main.duration + main.startLifetime.constantMax;
        _collisionParticles.Play();
        yield return new WaitForSeconds(delay);
        _collisionParticles.Stop();
    }
    #endregion
}
