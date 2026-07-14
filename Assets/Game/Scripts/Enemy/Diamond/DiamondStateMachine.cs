using UnityEngine;

public class DiamondStateMachine
{
    private DiamondState currentState;

    public void Initialize(DiamondState startState)
    {
        currentState = startState;
        currentState.Enter();
    }

    public void ChangeState(DiamondState newState)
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
