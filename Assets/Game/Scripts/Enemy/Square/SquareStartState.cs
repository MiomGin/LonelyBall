using UnityEngine;

public class SquareStartState : SquareState
{
    //private float squarePosX;
    //private float squarePosY;
    //private Vector3 squarePos;

    private Color currentColor;

    private float currentTime;
    private float startTime;

    public SquareStartState(SquareController _square) : base(_square)
    {
        currentColor = _square.sr.color;
        startTime = _square.squareStartTime;
    }

    public override void Enter()
    {
        //SetSquarePosition();

        currentColor.a = 0f;
        square.sr.color = currentColor;

        currentTime = 0f;

    }

    public override void Update()
    {
        if (!square.pool.canSpawn)
        {
            square.SwitchState(new SquareEndState(square));
        }
        currentTime = Mathf.Clamp(currentTime + Time.deltaTime, 0f, startTime);
        float t = currentTime / startTime;
        currentColor.a = Mathf.SmoothStep(currentColor.a, 1f, t);
        square.sr.color = currentColor;
        if(currentColor.a >= 0.99f)
        {
            square.SwitchState(new SquareWaitState(square));
        }
    }

}
