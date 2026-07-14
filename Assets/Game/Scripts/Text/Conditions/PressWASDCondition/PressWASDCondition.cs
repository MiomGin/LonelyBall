using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "TextConditions/Press WASD")]
public class PressWASDCondition : TextCondition
{
    private System.Action onSatisfied;
    private HashSet<KeyCode> keyPressed = new();

    public override void Initialize(System.Action callback)
    {
        keyPressed.Clear();
        onSatisfied = callback;
    }

    public override void Tick()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            keyPressed.Add(KeyCode.W);
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            keyPressed.Add(KeyCode.A);
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            keyPressed.Add(KeyCode.S);
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            keyPressed.Add(KeyCode.D);
        }

        if (keyPressed.Count == 4)
        {
            onSatisfied?.Invoke();
        }
    }

    public override void ResetCondition()
    {
        keyPressed.Clear();
        onSatisfied = null;
    }
}
