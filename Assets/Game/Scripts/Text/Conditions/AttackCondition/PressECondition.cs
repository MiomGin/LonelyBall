using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "TextConditions/Press E")]
public class PressECondition : TextCondition
{
    private System.Action onSatisfied;

    public override void Initialize(System.Action callback)
    {
        onSatisfied = callback;
    }

    public override void Tick()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            onSatisfied?.Invoke();
        }

    }

    public override void ResetCondition()
    {
        onSatisfied = null;

    }
}
