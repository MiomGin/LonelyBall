using UnityEngine;

public abstract class TextCondition : ScriptableObject
{
    public abstract void Initialize(System.Action onSatisfied);
    public abstract void Tick();
    public abstract void ResetCondition();
}