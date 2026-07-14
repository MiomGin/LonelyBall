using UnityEngine;

public class SquareStateMachine
{
    private SquareState currentState;

    public void Initialize(SquareState startState)
    {
        currentState = startState;
        currentState.Enter();
    }

    public void ChangeState(SquareState newState)
    {
        // 如果Square进入ExitState则先变透明再回收入池中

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
