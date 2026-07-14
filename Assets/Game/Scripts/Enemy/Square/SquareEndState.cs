using UnityEngine;

public class SquareEndState : SquareState
{
    private float currentTime;
    private float squareEndTime;
    private Color currentColor;
    public SquareEndState(SquareController _square) : base(_square)
    {
        currentColor = _square.sr.color;
        squareEndTime = _square.squareEndTime;
    }

    public override void Enter()
    {
        //square.rb.linearVelocity = Vector2.zero;
        currentTime = 0f;
    }

    public override void Update()
    {
        currentTime = Mathf.Clamp(currentTime + Time.deltaTime, 0f, squareEndTime);
        float t = currentTime / squareEndTime;
        currentColor.a = Mathf.SmoothStep(currentColor.a, 0f, t);
        square.sr.color = currentColor;

        if(square.sr.color.a <= 0.9f)
        {
            square.gameObject.layer = LayerMask.NameToLayer("Dead");
            foreach(Transform trigger in square.transform)
            {
                trigger.gameObject.layer = LayerMask.NameToLayer("Dead");
            }
        }
        
        if(square.sr.color.a <= 0.01f)
        {
            Exit();
        }
    }

    public override void Exit()
    {
        square.pool.DestroyInstance(square);
        //if (GameStateSystem.Instance.phaseCompleted)
        //{
        //    square.pool.canSpawn = false;
        //}
    }
}