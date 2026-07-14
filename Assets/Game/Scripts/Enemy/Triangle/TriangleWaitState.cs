using System.Runtime.CompilerServices;
using UnityEngine;

public class TriangleWaitState : TriangleState
{
    private float currentTime;
    private float waitTime;
    private int attackCount;        // 发射子弹次数

    private float rotSpeed;

    private ParticleSystem activeParticles;
    
    public TriangleWaitState(TriangleController _triangle, int? _attackCount) : base(_triangle)
    {
        activeParticles = _triangle.activeParticles;
        // 若传入了_attackCount则使用_attackCount, 否则用初始值
        attackCount = _attackCount ?? _triangle.attackCount;

        waitTime = _triangle.waitTime;
        rotSpeed = _triangle.rotSpeed;

    }
    public override void Enter()
    {
        activeParticles.Play();
        currentTime = 0f;
        
    }

    public override void Update()
    {
        if(!triangle.pool.canSpawn)
        {
            triangle.SwitchState(new TriangleEndState(triangle));
        }
        currentTime = Mathf.Clamp(currentTime + Time.deltaTime, 0f, waitTime);
        if(currentTime >= waitTime)
        {
            activeParticles.Stop();
            triangle.SwitchState(new TriangleAttackState(triangle, attackCount));
        }

    }

    public override void FixedUpdate()
    {
        RotateToPlayer();
    }

    public override void Exit()
    {
        base.Exit();
    }

    private void RotateToPlayer()
    {
        float currentAngle = triangle.rb.rotation;
        GameObject player = SetTargetPlayer();
        Vector2 triangleDir = player.transform.position - triangle.transform.position;
        
        // -89f为方向修正，由于三角尖角朝上所以需要让其初始为对向正右侧
        float targetAngle = Mathf.Atan2(triangleDir.y, triangleDir.x) * Mathf.Rad2Deg - 89f;
        triangle.rb.rotation = Mathf.LerpAngle(currentAngle, targetAngle, Time.fixedDeltaTime * rotSpeed);
    }

    private GameObject SetTargetPlayer()
    {
        GameObject player1 = GameObject.FindWithTag("Player1");
        //GameObject player2 = GameObject.FindWithTag("Player2");
        return player1;

        //if(player1.layer == LayerMask.NameToLayer("Dead"))
        //{
        //    return player2;
        //}
        //else if(player2.layer == LayerMask.NameToLayer("Dead"))
        //{
        //    return player1;
        //}
        //else
        //{
        //    float distance1 = Vector2.Distance(triangle.transform.position, player1.transform.position);
        //    float distance2 = Vector2.Distance(triangle.transform.position, player2.transform.position);

        //    if (distance1 < distance2)
        //    {
        //        return player1;
        //    }
        //    else
        //    {
        //        return player2;
        //    }
        //}
    }
}
