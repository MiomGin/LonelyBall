using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class L1Story : MonoBehaviour
{
    public UnityEvent onL1StorySkip;
    public UnityEvent onL1StoryDone;

    public void L1StorySkip()
    {
        onL1StorySkip?.Invoke();
    }
    public void L1StoryDone()
    {
        onL1StoryDone?.Invoke();
    }
}
