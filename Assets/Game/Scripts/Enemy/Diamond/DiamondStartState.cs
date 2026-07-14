using UnityEngine;
public class DiamondStartState : DiamondState
{
    private Color currentColor;

    private float currentTime;
    private float startTime;

    public DiamondStartState(DiamondController _diamond) : base(_diamond)
    {
        currentColor = _diamond.sr.color;
        startTime = _diamond.startTime;
    }

    public override void Enter()
    {

        currentColor.a = 0f;
        diamond.sr.color = currentColor;

        currentTime = 0f;

    }

    public override void Update()
    {
        
        currentTime = Mathf.Clamp(currentTime + Time.deltaTime, 0f, startTime);
        float t = currentTime / startTime;
        currentColor.a = Mathf.SmoothStep(currentColor.a, 1f, t);
        diamond.sr.color = currentColor;
        if (currentColor.a >= 0.99f)
        {
            diamond.SwitchState(new DiamondWaitState(diamond));
        }
    }

    
}
