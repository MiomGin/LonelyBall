using UnityEngine;

public class StartState : PlayerState
{
    private float startPosX;
    private Vector3 startPos;
    private float currentTime;
    private float startTime;
    private Color currentColor;     // Player的Sr当前Color

    public StartState(PlayerController _player) : base(_player)
    {
        currentColor = _player.sr.color;

        startPosX = _player.startPosX;
        startTime = _player.startTime;
    }

    public override void Enter()
    {
        player.gameObject.layer = LayerMask.NameToLayer("PlayerDefaultLayer");
        startPos = new Vector3(startPosX, 1f, 0f);
        player.transform.position = startPos;
        currentColor.a = 0f;
        player.sr.color = currentColor;

    }

    public override void Update()
    {
        currentTime = Mathf.Clamp(currentTime + Time.deltaTime, 0f, startTime);
        float t = currentTime / startTime;

        currentColor.a = Mathf.SmoothStep(currentColor.a, 1f, t);
        player.sr.color = currentColor;

        startPos.y = Mathf.SmoothStep(startPos.y, 0f, t);
        player.transform.position = startPos;



        if (t >= 1)
        {

            player.SwitchState(new IdleState(player));
        }
    }

    public override void Exit()
    {
        // 启用EnemySystem
        //GameStateSystem.Instance.state = GameStateSystem.GameStates.STATE1;
        //if (GameStateSystem.Instance != null)
        //{
        //    GameStateSystem.Instance.StartLevel();
        //}
        
    }

}
