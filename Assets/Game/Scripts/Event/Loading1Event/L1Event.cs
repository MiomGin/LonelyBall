using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class L1Event : MonoBehaviour
{
    public UnityEvent onEnterPressed;
    public UnityEvent refreshEnterPressed;

    private bool canPress = false;

    public void Update()
    {
        if (canPress && Input.GetKeyDown(KeyCode.Return))
        {
            canPress = false;
            onEnterPressed?.Invoke();
        }
    }
    public void RefreshEnterPressed()
    {
        refreshEnterPressed?.Invoke();
    }

    public void CanPress()
    {
        canPress = true;
    }
}
