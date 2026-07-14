using System.Net.NetworkInformation;
using UnityEngine;
using UnityEngine.InputSystem.DualShock.LowLevel;

public class DiamondAttackState : DiamondState
{
    private float currentTime;
    private float attackTime;

    private float maxDistance;

    private LayerMask[] hitMasks;

    private BoxCollider2D laserTrigger;

    private bool setReachParticles;
    public DiamondAttackState(DiamondController _diamond) : base(_diamond)
    {
        attackTime = _diamond.attackTime;
        hitMasks = _diamond.hitMasks;
        laserTrigger = _diamond.laserTrigger;
    }

    public override void Enter()
    {
        diamond.soundFX.clip = diamond.attackSound;
        diamond.soundFX.Play();
        diamond.shootParticles.Play();
        setReachParticles = false;
        diamond.diamondLaser.gameObject.SetActive(true);
        currentTime = 0f;
        maxDistance = 100f;
    }

    public override void Update()
    {
        if (!diamond.pool.canSpawn)
        {
            diamond.shootParticles.Stop();
            diamond.reachParticles.Stop();
            diamond.diamondLaser.gameObject.SetActive(false);
            diamond.SwitchState(new DiamondEndState(diamond));
        }
        diamond.shootParticles.transform.position = diamond.particlePoint.position;
        ShootLaser();

        currentTime = Mathf.Clamp(currentTime + Time.deltaTime, 0f, attackTime);

        if(currentTime >= attackTime)
        {
            diamond.soundFX.Stop();
            diamond.shootParticles.Stop();
            diamond.reachParticles.Stop();
            diamond.diamondLaser.gameObject.SetActive(false);
            diamond.SwitchState(new DiamondEndState(diamond));
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    public override void Exit()
    {
        //diamond.shootParticles.Stop();
        //diamond.reachParticles.Stop();
        //diamond.diamondLaser.gameObject.SetActive(false);
    }

    private void ShootLaser()
    {
        Vector2 firePoint = diamond.firePoint.position;
        Vector2 fireDir = diamond.firePoint.up;
        RaycastHit2D hit;
        Vector2 endPoint;
        
        LayerMask hitMask = GetLayerMask(hitMasks);
        hit = Physics2D.Raycast(firePoint, fireDir, maxDistance, hitMask);
        
        if (hit.collider != null)
        {
            endPoint = hit.point;
            diamond.reachParticles.transform.position = hit.point;
            if (!setReachParticles)
            {
                diamond.reachParticles.Play();
                setReachParticles = true;
            }
            
        }
        else
        {
            endPoint = firePoint + fireDir * maxDistance;
        }

        float laserLength = Vector2.Distance(firePoint, endPoint);
        laserTrigger.size = new Vector2(0.2f, laserLength);
        laserTrigger.offset = new Vector2(0f, laserLength / 2);
        
        diamond.diamondLaser.SetPosition(0, firePoint);
        diamond.diamondLaser.SetPosition(1, endPoint);

    }

    private LayerMask GetLayerMask(LayerMask[] _hitMasks)
    {
        LayerMask hitCombinedMask = 0;

        foreach (var _hitMask in _hitMasks)
        {
            hitCombinedMask |= _hitMask; // 把每个 LayerMask 叠加在一起
        }

        return hitCombinedMask;
    }

}
