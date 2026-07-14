using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "TextConditions/Wait")]
public class WaitCondition : TextCondition
{
    public float waitTime = 3f;

    private System.Action onSatisfied;
    private float timer;
    private bool triggered;

    public override void Initialize(System.Action callback)
    {
        onSatisfied = callback;
        timer = 0f;
        triggered = false;
    }

    public override void Tick()
    {
        if (triggered) return;

        timer += Time.deltaTime;
        if (timer >= waitTime)
        {
            triggered = true;
            onSatisfied?.Invoke();
        }
    }

    public override void ResetCondition()
    {
        timer = 0f;
        triggered = false;
        onSatisfied = null;
    }
}