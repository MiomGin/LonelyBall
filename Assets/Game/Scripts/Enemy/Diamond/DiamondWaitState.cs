using UnityEngine;

public class DiamondWaitState : DiamondState
{
    private float waitTime;
    private float currentTime;
    private float rotSpeed;
    private float moveSpeed;

    public DiamondWaitState(DiamondController _diamond) : base(_diamond)
    {
        waitTime = Random.Range(_diamond.minWaitTime, _diamond.maxWaitTime);
        rotSpeed = _diamond.rotSpeed;
        moveSpeed = _diamond.moveSpeed;
    }

    public override void Enter()
    {
        currentTime = 0f;
    }

    public override void Update()
    {
        if (!diamond.pool.canSpawn)
        {
            diamond.SwitchState(new DiamondEndState(diamond));
        }
        currentTime = Mathf.Clamp(currentTime + Time.deltaTime, 0f, waitTime);
        if(currentTime >= waitTime)
        {
            //Exit();
            diamond.SwitchState(new DiamondAttackState(diamond));
        }
    }

    public override void FixedUpdate()
    {
        RotToPlayer();
        MoveToPlayer();
    }

    public override void Exit()
    {
        diamond.rb.velocity = Vector2.zero;
    }

    private void RotToPlayer()
    {
        float currentAngle = diamond.rb.rotation;
        GameObject player = SetTargetPlayer();
        Vector2 diamondDir = player.transform.position - diamond.transform.position;

        // -89f为方向修正，由于三角尖角朝上所以需要让其初始为对向正右侧
        float targetAngle = Mathf.Atan2(diamondDir.y, diamondDir.x) * Mathf.Rad2Deg - 89f;
        diamond.rb.rotation = Mathf.LerpAngle(currentAngle, targetAngle, Time.fixedDeltaTime * rotSpeed);
    }

    private void MoveToPlayer()
    {
        GameObject player = SetTargetPlayer();
        Vector2 moveDir = new Vector2(player.transform.position.x - diamond.transform.position.x,0f);
        if (Mathf.Abs(moveDir.x) < 0.5f)
        {
            diamond.rb.velocity = Vector2.zero;
        }
        else
        {
            diamond.rb.velocity = moveDir.normalized * moveSpeed;
        }
    }

    private GameObject SetTargetPlayer()
    {
        GameObject player1 = GameObject.FindWithTag("Player1");
        return player1;

        //GameObject player2 = GameObject.FindWithTag("Player2");

        //if (player1.layer == LayerMask.NameToLayer("Dead"))
        //{
        //    return player2;
        //}
        //else if (player2.layer == LayerMask.NameToLayer("Dead"))
        //{
        //    return player1;
        //}
        //else
        //{
        //    float distance1 = Vector2.Distance(diamond.transform.position, player1.transform.position);
        //    float distance2 = Vector2.Distance(diamond.transform.position, player2.transform.position);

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
