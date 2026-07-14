using UnityEngine;
using System.Collections;
public class TriangleBulletController : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    public AudioSource soundFX;
    public AudioClip bulletSound;

    private Vector2 inVelocity;
    private float currentTime;
    public float lifeTime;
    private bool reachLifeTime;

    public ParticleSystem collisionParticles;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        inVelocity = rb.velocity;
        reachLifeTime = false;
    }

    // Update is called once per frame
    void Update()
    {
        currentTime = Mathf.Clamp(currentTime + Time.deltaTime, 0f, lifeTime);
    }

    private void FixedUpdate()
    {
        if (!reachLifeTime)
        {
            if (currentTime >= lifeTime)
            {
                reachLifeTime = true;

                rb.velocity = Vector2.zero;

                Color currentColor = sr.color;
                currentColor.a = 0f;
                sr.color = currentColor;

                StartCoroutine(PlayEndParticles(collisionParticles));
                
            }
        }     
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        soundFX.PlayOneShot(bulletSound);
        gameObject.layer = LayerMask.NameToLayer("InCollider");
        foreach(Transform _bulletTrigger in transform)
        {
            _bulletTrigger.gameObject.layer = LayerMask.NameToLayer("InTrigger");
        }

        Vector2 contactPoint = collision.contacts[0].point;
        Vector2 normal = collision.contacts[0].normal;

        // 计算反射方向
        Vector2 reflectVelocity = Vector2.Reflect(inVelocity, normal);

        // 设置新的速度
        rb.velocity = reflectVelocity;
        inVelocity = rb.velocity;

        // 让子弹旋转方向指向新的反射方向
        float angle = Mathf.Atan2(reflectVelocity.y, reflectVelocity.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 89f);

        // 设置粒子朝向
        collisionParticles.transform.position = contactPoint;
        collisionParticles.transform.rotation = Quaternion.LookRotation(Vector3.forward, normal);

        // 协程：播放完后停止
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

    // 子弹生命周期结束粒子
    private IEnumerator PlayEndParticles(ParticleSystem _endParticles)
    {
        var main = _endParticles.main;
        float delay = main.duration + main.startLifetime.constantMax;
        _endParticles.Play();
        yield return new WaitForSeconds(delay);
        _endParticles.Stop();
        Destroy(gameObject);
    }



}
