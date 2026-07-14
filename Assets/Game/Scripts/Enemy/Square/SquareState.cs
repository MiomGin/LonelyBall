using UnityEngine;

public class SquareState
{
    protected SquareController square;

    public SquareState(SquareController _square)
    {
        this.square = _square;
    }

    public virtual void Enter() { }
    public virtual void Update() { }
    public virtual void FixedUpdate() { }
    public virtual void Exit() { }
}
