using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(menuName = "TextConditions/Press Space Tri")]
public class PressSpaceTriCondition : TextCondition
{
    
    private System.Action onSatisfied;
    private List<KeyCode> keyPressed = new();

    public override void Initialize(System.Action callback)
    {
        keyPressed.Clear();
        onSatisfied = callback;
    }

    public override void Tick()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            keyPressed.Add(KeyCode.Space);
            
        }
        if(keyPressed.Count == 3)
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
