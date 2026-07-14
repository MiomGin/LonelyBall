using UnityEngine;

// Player 状态机 用于切换状态
public class PlayerStateMachine
{
    private PlayerState currentState;

    public void Initialize(PlayerState startState)
    {
        currentState = startState;
        currentState.Enter();
    }

    public void ChangeState(PlayerState newState)
    {
        if(currentState is DeadState)
        {
            return; // DeadState不能更新
        }
        currentState.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public void Update()
    {
        currentState.Update();
    }

    public void FixedUpdate()
    {
        currentState.FixedUpdate();
    }
}
