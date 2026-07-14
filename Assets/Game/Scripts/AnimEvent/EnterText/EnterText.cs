using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnterText : MonoBehaviour
{
    public UnityEvent doneEnterTextIn;
    public UnityEvent doneEnterTextOut;

    public void DoneEnterTextIn()
    {
        doneEnterTextIn?.Invoke();
    }

    public void DoneEnterTextOut()
    {
        doneEnterTextOut?.Invoke();
    }
}
