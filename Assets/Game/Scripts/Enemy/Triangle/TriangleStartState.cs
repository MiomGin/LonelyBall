using UnityEngine;

public class TriangleStartState : TriangleState
{
    private float startPosX;
    private float startPosY;
    private float startRotZ;
    private Vector3 startPos;

    private Color currentColor;
    private float currentTime;
    private float startTime;

    public TriangleStartState(TriangleController _triangle) : base(_triangle)
    {
        currentColor = _triangle.sr.color;
        startTime = _triangle.startTime;
    }

    public override void Enter()
    {
        currentColor.a = 0f;
        triangle.sr.color = currentColor;

        currentTime = 0f;

        triangle.activeParticles.Stop();
    }

    public override void Update()
    {
        if (!triangle.pool.canSpawn)
        {
            triangle.SwitchState(new TriangleEndState(triangle));
        }
        currentTime = Mathf.Clamp(currentTime + Time.deltaTime, 0f, startTime);
        float t = currentTime / startTime;
        currentColor.a = Mathf.SmoothStep(currentColor.a, 1f, t);
        triangle.sr.color = currentColor;
        if (currentColor.a >= 0.99f)
        {
            triangle.SwitchState(new TriangleWaitState(triangle, null));
        }
    }


    public override void Exit()
    {

    }

    

    
}
