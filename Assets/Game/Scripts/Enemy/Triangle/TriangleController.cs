using UnityEngine;

public class TriangleController : MonoBehaviour
{
    
    public int layer;
    public SpriteRenderer sr;
    public Rigidbody2D rb;
    public AudioSource soundFX;
    public AudioClip shootSound;

    public BasePool pool;

    public float startTime;     // start状态时长

    public float waitTime;      // wait状态时长
    public float rotSpeed;      // wait状态旋转速度
    public int attackCount;     // 剩余攻击次数

    public Transform firePoint;         // 射击点
    public GameObject bulletPrefab;     // 三角子弹预制体
    public float bulletForce;           // 射击力度

    public float endTime;

    private TriangleStateMachine stateMachine;

    public ParticleSystem activeParticles;
    private void Awake()
    {
        stateMachine = new TriangleStateMachine();
        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        stateMachine.Initialize(new TriangleStartState(this));
        activeParticles.Stop();
    }

    // Update is called once per frame
    void Update()
    {
        stateMachine.Update();
    }

    private void FixedUpdate()
    {
        stateMachine.FixedUpdate();
    }

    public void SwitchState(TriangleState newState)
    {
        stateMachine.ChangeState(newState);
    }

    public void InitTriangleLayer()
    {
        layer = Random.Range(1, 100) % 2;
        switch (layer)
        {
            case 0:
                gameObject.layer = LayerMask.NameToLayer("FromLeftCollider");
                break;
            case 1:
                gameObject.layer = LayerMask.NameToLayer("FromRightCollider");
                break;
        }
    }

    public void InitTrianglePosition()
    {
        float startPosX = 0f, startPosY = 0f, startRotZ = 0f;
        Vector3 startPos;
        switch (layer)
        {
            case 0:
                startPosX = -9.7f;
                startPosY = Random.Range(-3f, 3f);
                startRotZ = -89f;
                break;
            case 1:
                startPosX = 9.7f;
                startPosY = Random.Range(-3f, 3f);
                startRotZ = 91f;
                break;
        }
        startPos = new Vector3(startPosX, startPosY, 0f);
        transform.position = startPos;
        transform.rotation = Quaternion.Euler(0, 0, startRotZ);
    }
}
