using UnityEngine;

public class TriangleAttackState : TriangleState
{
    private int attackCount;

    private Transform firePoint;
    private GameObject bulletPrefab;
    private float bulletForce;
    public TriangleAttackState(TriangleController _triangle, int _attackCount) : base(_triangle)
    {
        attackCount = _attackCount;
        bulletPrefab = _triangle.bulletPrefab;
        firePoint = _triangle.firePoint;
        bulletForce = _triangle.bulletForce;
    }
    public override void Enter()
    {
        //if (!triangle.pool.canSpawn)
        //{
        //    triangle.SwitchState(new TriangleEndState(triangle));
        //}
        triangle.soundFX.PlayOneShot(triangle.shootSound);
        FireBullet();
        attackCount--;
        if(attackCount > 0)
        {
            triangle.SwitchState(new TriangleWaitState(triangle, attackCount));
        }
        else
        {
            triangle.SwitchState(new TriangleEndState(triangle));
        }
    }

    private void FireBullet()
    {
        GameObject bullet = GameObject.Instantiate(bulletPrefab, firePoint.position, triangle.transform.rotation);
        bullet.transform.SetParent(triangle.pool.transform);
        SetBulletLayer(bullet);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        SpriteRenderer sr = bullet.GetComponent<SpriteRenderer>();
        rb.AddForce(firePoint.up * bulletForce,ForceMode2D.Impulse);
    }

    private void SetBulletLayer(GameObject _bullet)
    {
        if(triangle.layer == 0)
        {
            _bullet.layer = LayerMask.NameToLayer("FromLeftCollider");
            foreach(Transform _bulletTrigger in _bullet.transform)
            {
                _bulletTrigger.gameObject.layer = LayerMask.NameToLayer("FromLeftTrigger");
            }
        }
        else
        {
            _bullet.layer = LayerMask.NameToLayer("FromRightCollider");
            foreach (Transform _bulletTrigger in _bullet.transform)
            {
                _bulletTrigger.gameObject.layer = LayerMask.NameToLayer("FromRightTrigger");
            }
        }
    }
}
