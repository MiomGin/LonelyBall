using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using Unity.Cinemachine;
using System.Collections.Generic;

public class SquareController : MonoBehaviour
{
    public SpriteRenderer sr;
    public Rigidbody2D rb;
    //public Animator anim;
    public AudioSource soundFX;
    public AudioClip collisionSound;
    //public AudioClip attackSound;

    public GameObject colliderSquare;
    public GameObject triggerSquare;

    [HideInInspector] public BasePool pool;
    [HideInInspector] public AttackType attackType;
    //[HideInInspector] public SpawnInfo spawnInfo;

    public float squareStartTime;

    public float squareWaitTime;
    public float squareWaitSpeed;

    
    public float squareAttackDuration;
    public float squareAttackSpeed;

    public float squareEndTime;

    public float shakeCamStrength;

    public ParticleSystem squareActiveParticles;
    public ParticleSystem squareCollisionParticles;
    

    [HideInInspector] public int layer;

    private SquareStateMachine stateMachine;
    private void Awake()
    {
        stateMachine = new SquareStateMachine();
        //InitSquareLayer();
    }

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        //anim = GetComponent<Animator>();
        stateMachine.Initialize(new SquareStartState(this));
        squareActiveParticles.Stop();
    }

    private void Update()
    {
        stateMachine.Update();
    }
    private void FixedUpdate()
    {
        stateMachine.FixedUpdate();
    }
    public void SwitchState(SquareState newState)
    {
        stateMachine.ChangeState(newState);
    }

    public void SetEndState()
    {
        SwitchState(new SquareEndState(this));
    }

    public void InitSquareLayer()
    {
        //if(attackType == AttackType.Random)
        //{
        //    layer = Random.Range(1, 100) % 4;
        //}
        //else
        //{
        //    layer = spawnInfo.layer;
        //}
        layer = Random.Range(1, 100) % 4;
        
        switch (layer)
        {
            case 0:
                colliderSquare.layer = LayerMask.NameToLayer("FromUpCollider");
                triggerSquare.layer = LayerMask.NameToLayer("FromUpTrigger");
                break;
            case 1:
                colliderSquare.layer = LayerMask.NameToLayer("FromDownCollider");
                triggerSquare.layer = LayerMask.NameToLayer("FromDownTrigger");
                break;
            case 2:
                colliderSquare.layer = LayerMask.NameToLayer("FromLeftCollider");
                triggerSquare.layer = LayerMask.NameToLayer("FromLeftTrigger");
                break;
            case 3:
                colliderSquare.layer = LayerMask.NameToLayer("FromRightCollider");
                triggerSquare.layer = LayerMask.NameToLayer("FromRightTrigger");
                break;
        }
    }

    public void InitSquarePosition()
    {
        float squarePosX = 0f, squarePosY = 0f;
        Vector3 squarePos;

        //if (attackType == AttackType.Random)
        //{
        //    switch (layer)
        //    {
        //        case 0:
        //            squarePosX = Random.Range(-7.5f, 7.5f);
        //            squarePosY = 7;
        //            break;
        //        case 1:
        //            squarePosX = Random.Range(-7.5f, 7.5f);
        //            squarePosY = -7;
        //            break;
        //        case 2:
        //            squarePosX = -9.7f;
        //            squarePosY = Random.Range(-5f, 5f);
        //            break;
        //        case 3:
        //            squarePosX = 9.7f;
        //            squarePosY = Random.Range(-5f, 5f);
        //            break;
        //    }

        //}
        //else
        //{
        //    switch (layer)
        //    {
        //        case 0:
        //            squarePosX = spawnInfo.spawnPosX;
        //            squarePosY = 7;
        //            break;
        //        case 1:
        //            squarePosX = spawnInfo.spawnPosX;
        //            squarePosY = -7;
        //            break;
        //        case 2:
        //            squarePosX = -9.7f;
        //            squarePosY = spawnInfo.spawnPosY;
        //            break;
        //        case 3:
        //            squarePosX = 9.7f;
        //            squarePosY = spawnInfo.spawnPosY;
        //            break;
        //    }
        //}
        switch (layer)
        {
            case 0:
                squarePosX = Random.Range(-7.5f, 7.5f);
                squarePosY = 7;
                break;
            case 1:
                squarePosX = Random.Range(-7.5f, 7.5f);
                squarePosY = -7;
                break;
            case 2:
                squarePosX = -9.7f;
                squarePosY = Random.Range(-5f, 5f);
                break;
            case 3:
                squarePosX = 9.7f;
                squarePosY = Random.Range(-5f, 5f);
                break;
        }
        squarePos = new Vector3(squarePosX, squarePosY, 0f);
        transform.position = squarePos;

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            soundFX.PlayOneShot(collisionSound);
            CinemachineImpulseSource impulse = GetComponent<CinemachineImpulseSource>();

            // 获取碰撞点和法线方向（可选）
            Vector2 contactPoint = collision.contacts[0].point;
            Vector2 normal = collision.contacts[0].normal;

            Vector3 worldImpulseDir = normal; // 世界方向

            // 转换为相机本地方向（相机震动是按本地方向加位移的）
            Vector3 cameraRelativeDir = Camera.main.transform.InverseTransformDirection(worldImpulseDir);

            // 触发震动
            impulse.GenerateImpulse(cameraRelativeDir.normalized * shakeCamStrength);

            // 设置粒子位置和朝向
            squareCollisionParticles.transform.position = contactPoint;
            squareCollisionParticles.transform.rotation = Quaternion.LookRotation(Vector3.forward, normal);

            // 播放粒子
            squareCollisionParticles.Play();

            // 协程：播放完后停止
            StartCoroutine(StopAfterPlay(squareCollisionParticles));
            SwitchState(new SquareEndState(this));
        }
    }

    private IEnumerator StopAfterPlay(ParticleSystem _squareEndParticles)
    {
        var main = _squareEndParticles.main;
        float delay = main.duration + main.startLifetime.constantMax;

        yield return new WaitForSeconds(delay);
        _squareEndParticles.Stop();
    }

}
