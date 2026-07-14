using UnityEngine;

public class SquareWaitState : SquareState
{
    private Vector2 squareDir;

    private float squareDistance;

    private float squareWaitSpeed;

    private GameObject targetPlayer;

    private float squareWaitTime;
    private float squareWaitTimer;

    private float squareWaitAlpha;
    public SquareWaitState(SquareController _square) : base(_square)
    {   
        if(_square.attackType == AttackType.Random)
        {
            squareWaitTime = 1.2f * _square.squareWaitTime;
        }
        else
        {
            squareWaitTime = 0.5f * _square.squareWaitTime;
        }
        squareWaitSpeed = _square.squareWaitSpeed;
    }

    public override void Enter()
    {
        square.squareActiveParticles.Play();
        SetTargetPlayer();
    }

    public override void Update()
    {
        if (!square.pool.canSpawn)
        {
            square.SwitchState(new SquareEndState(square));
        }

        squareWaitTimer = Mathf.Clamp(squareWaitTimer + Time.deltaTime, 0f, squareWaitTime);

        SetSquareDirection();
    

        if (squareWaitTimer >= squareWaitTime)
        {
            square.sr.color = Color.white;
            //square.anim.SetTrigger("Idle");
            // ÇÐ»»µ½AttackState;
            square.SwitchState(new SquareAttackState(square));
            
            
        }
        else if (squareWaitTimer >= squareWaitTime - 0.35f)
        {
            square.sr.color = Color.red;
        }
    }

    public override void FixedUpdate()
    {
        if (Mathf.Abs(squareDistance) < 0.1f || square.attackType != AttackType.Random || squareWaitTimer >= squareWaitTime - 0.25f)
        {
            square.rb.velocity = Vector2.zero;
        }
        else
        {
            square.rb.velocity = squareDir.normalized * squareWaitSpeed;
        }    
    }

    public override void Exit()
    {
        square.squareActiveParticles.Stop();
    }

    private void SetSquareDirection()
    {
        switch (square.layer)
        {
            case 0:
            case 1:
                squareDistance = targetPlayer.transform.position.x - square.transform.position.x;
                squareDir = new Vector2(squareDistance, 0f);
                break;
            case 2:
            case 3:
                squareDistance = targetPlayer.transform.position.y - square.transform.position.y;
                squareDir = new Vector2(0f , squareDistance);
                break;

        }
    }

    private void SetTargetPlayer()
    {
        GameObject player1 = GameObject.FindWithTag("Player1");
        targetPlayer = player1;

        //if(player1.layer == LayerMask.NameToLayer("Dead"))
        //{
        //    targetPlayer = player2;
        //}
        //else if(player2.layer == LayerMask.NameToLayer("Dead"))
        //{
        //    targetPlayer = player1;
        //}
        //else
        //{
        //    float player1ToSquare;
        //    float player2ToSquare;
        //    switch (square.layer)
        //    {
        //        case 0:
        //        case 1:
        //            player1ToSquare = Mathf.Abs(player1.transform.position.x - square.transform.position.x);

        //            if (player1ToSquare <= player2ToSquare)
        //            {
        //                targetPlayer = player1;
        //            }
        //            else
        //            {
        //                targetPlayer = player2;
        //            }
        //            break;

        //        case 2:
        //        case 3:
        //            player1ToSquare = Mathf.Abs(player1.transform.position.y - square.transform.position.y);
        //            player2ToSquare = Mathf.Abs(player2.transform.position.y - square.transform.position.y);

        //            if (player1ToSquare <= player2ToSquare)
        //            {
        //                targetPlayer = player1;
        //            }
        //            else
        //            {
        //                targetPlayer = player2;
        //            }
        //            break;

        //    }
        //}
        

    }


}
