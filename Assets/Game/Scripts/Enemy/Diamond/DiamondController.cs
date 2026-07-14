using UnityEngine;

public class DiamondController : MonoBehaviour
{
    public SpriteRenderer sr;
    public Rigidbody2D rb;
    public AudioSource soundFX;
    public AudioClip attackSound;

    public BasePool pool;

    public LineRenderer diamondLaser;

    public float startTime;

    public float minWaitTime;
    public float maxWaitTime;
    
    public float rotSpeed;
    public float moveSpeed;

    public float attackTime;

    public float endTime;
    public int layer;

    public Transform firePoint;        // 激光起始点
    public Transform particlePoint;    // 粒子发射点

    public LayerMask[] hitMasks;

    public BoxCollider2D laserTrigger;

    public ParticleSystem shootParticles;
    public ParticleSystem reachParticles;

    private DiamondStateMachine stateMachine;
    private void Awake()
    {
        stateMachine = new DiamondStateMachine();
        //InitSquareLayer();
    }

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        stateMachine.Initialize(new DiamondStartState(this));
        shootParticles.Stop();
        reachParticles.Stop();
        diamondLaser.gameObject.SetActive(false);
    }

    private void Update()
    {
        stateMachine.Update();
    }
    private void FixedUpdate()
    {
        stateMachine.FixedUpdate();
    }
    public void SwitchState(DiamondState newState)
    {
        stateMachine.ChangeState(newState);
    }

    public void InitDiamondLayer()
    {
        layer = Random.Range(1, 100) % 2;
        switch (layer)
        {
            case 0:
                gameObject.layer = LayerMask.NameToLayer("FromUpTrigger");
                break;
            case 1:
                gameObject.layer = LayerMask.NameToLayer("FromDownTrigger");
                break;
        }
    }

    public void InitDiamondPosition()
    {

        float diamondPosX = Random.Range(-5f, 5f);
        float diamondPosY = 0f, diamondRotZ = 0f;
        Vector3 diamondPos;
        switch (layer)
        {
            case 0:
                diamondPosY = 5.8f;
                diamondRotZ = 180f;
                break;
            case 1:
                diamondPosY = -5.8f;
                diamondRotZ = 0f;
                break;
        }
        diamondPos = new Vector3(diamondPosX, diamondPosY, 0f);
        transform.position = diamondPos;
        transform.rotation = Quaternion.Euler(0f, 0f, diamondRotZ);
    }
}
