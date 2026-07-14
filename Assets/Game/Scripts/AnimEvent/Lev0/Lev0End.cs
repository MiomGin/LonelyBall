using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Lev0End : MonoBehaviour
{
    public UnityEvent onLev0End;

    public void OnLev0End()
    {
        onLev0End?.Invoke();
    }
}
