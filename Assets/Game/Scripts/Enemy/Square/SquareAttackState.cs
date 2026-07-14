using UnityEngine;

public class SquareAttackState : SquareState
{
    private Vector2 squareDir;

    private float currentTime;          // 进入最大速度计时器
    private float squareAttckDuration;  // 进入最大速度缓冲时间
    private float currentSpeed;         
    private float squareAttackSpeed;    // 最大速度
    public SquareAttackState(SquareController _square) : base(_square)
    {
        squareAttackSpeed = _square.squareAttackSpeed;
        if(_square.attackType == AttackType.Random)
        {
            squareAttckDuration = _square.squareAttackDuration;
        }
        else
        {
            squareAttckDuration = 0.5f * _square.squareAttackDuration;
        }
        
    }

    public override void Enter()
    {
        square.squareActiveParticles.Play();

        //square.soundFX.clip = square.attackSound;
        //square.soundFX.Play();

        SetSquareDirection();
        currentSpeed = 0f;
        currentTime = 0f;
    }

    public override void Update()
    {
        currentTime = Mathf.Clamp(currentTime + Time.deltaTime, 0f, squareAttckDuration);
        float t = currentTime / squareAttckDuration;
        currentSpeed = Mathf.SmoothStep(currentSpeed, squareAttackSpeed, t);
        if(currentSpeed >= squareAttackSpeed - 0.01f)
        {
            currentSpeed = squareAttackSpeed;
        }
    }

    public override void FixedUpdate()
    {
        square.rb.velocity = squareDir * currentSpeed;
    }

    public override void Exit()
    {
        //square.soundFX.Stop();
        //square.soundFX = null;

        square.squareActiveParticles.Stop();
    }

    private void SetSquareDirection()
    {
        switch (square.layer)
        {
            case 0:
                squareDir = new Vector2(0, -1);
                break;
            case 1:
                squareDir = new Vector2(0, 1);
                break;
            case 2:
                squareDir = new Vector2(1, 0);
                break;
            case 3:
                squareDir = new Vector2(-1, 0);
                break;

        }
    }

}
