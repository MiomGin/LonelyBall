using UnityEngine;

public class TriangleStateMachine
{
    private TriangleState currentState;

    public void Initialize(TriangleState startState)
    {
        currentState = startState;
        currentState.Enter();
    }

    public void ChangeState(TriangleState newState)
    {
        // 如果Triangle进入ExitState则先变透明再回收入池中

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
