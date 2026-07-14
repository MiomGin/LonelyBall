using UnityEngine;

public class TriangleState
{
    protected TriangleController triangle;

    public TriangleState(TriangleController _triangle)
    {
        this.triangle = _triangle;
    }

    public virtual void Enter() { }
    public virtual void Update()
    {
        
    }
    public virtual void FixedUpdate() { }
    public virtual void Exit() { }

}
