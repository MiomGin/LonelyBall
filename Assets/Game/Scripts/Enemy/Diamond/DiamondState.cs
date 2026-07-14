using UnityEngine;

public class DiamondState
{
    protected DiamondController diamond;

    public DiamondState(DiamondController _diamond)
    {
        this.diamond = _diamond;
    }

    public virtual void Enter() { }
    public virtual void Update()
    {
        
    }
    public virtual void FixedUpdate() { }
    public virtual void Exit() { }
}
