using UnityEngine;

public class TriangleEndState : TriangleState
{

    private float currentTime;
    private float endTime;
    private Color currentColor;
    public TriangleEndState(TriangleController _triangle) : base(_triangle)
    {
        currentColor = _triangle.sr.color;
        endTime = _triangle.endTime;
    }


    public override void Enter()
    {
        
        triangle.activeParticles.Stop();
        //square.rb.linearVelocity = Vector2.zero;
        currentTime = 0f;
    }

    public override void Update()
    {
        currentTime = Mathf.Clamp(currentTime + Time.deltaTime, 0f, endTime);
        float t = currentTime / endTime;
        currentColor.a = Mathf.SmoothStep(currentColor.a, 0f, t);
        triangle.sr.color = currentColor;

        if (triangle.sr.color.a <= 0.9f)
        {
            triangle.gameObject.layer = LayerMask.NameToLayer("Dead");
            foreach (Transform trigger in triangle.transform)
            {
                trigger.gameObject.layer = LayerMask.NameToLayer("Dead");
            }
        }

        if (triangle.sr.color.a <= 0.01f)
        {
            Exit();
        }
    }

    public override void Exit()
    {
        // 收回对象池
        //TrianglePool.Instance.DestroyTriangle(triangle);
        triangle.pool.DestroyInstance(triangle);
        //if (GameStateSystem.Instance.phaseCompleted)
        //{
        //    triangle.pool.canSpawn = false;
        //}
    }
}
