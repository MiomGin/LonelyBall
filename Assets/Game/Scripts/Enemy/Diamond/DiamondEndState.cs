using UnityEngine;
public class DiamondEndState : DiamondState
{
    private float currentTime;
    private float endTime;
    private Color currentColor;
    public DiamondEndState(DiamondController _diamond) : base(_diamond)
    {
        currentColor = _diamond.sr.color;
        endTime = _diamond.endTime;
    }

    public override void Enter()
    {
        //diamond.shootParticles.Stop();
        //diamond.reachParticles.Stop();
        diamond.soundFX = null;
        //square.rb.linearVelocity = Vector2.zero;
        currentTime = 0f;
    }

    public override void Update()
    {
        currentTime = Mathf.Clamp(currentTime + Time.deltaTime, 0f, endTime);
        float t = currentTime / endTime;
        currentColor.a = Mathf.SmoothStep(currentColor.a, 0f, t);
        diamond.sr.color = currentColor;

        if (diamond.sr.color.a <= 0.9f)
        {
            diamond.gameObject.layer = LayerMask.NameToLayer("Dead");
            diamond.diamondLaser.gameObject.layer = LayerMask.NameToLayer("Dead");
        }

        if (diamond.sr.color.a <= 0.01f)
        {
            Exit();
        }
    }

    public override void Exit()
    {
        // Ïú»ÙÊµÀý
        //DiamondPool.Instance.DestroyDiamond(diamond);
        diamond.pool.DestroyInstance(diamond);
        //if (GameStateSystem.Instance.phaseCompleted)
        //{
        //    diamond.pool.canSpawn = false;
        //}
    }

}
