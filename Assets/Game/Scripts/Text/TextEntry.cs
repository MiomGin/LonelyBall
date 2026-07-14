using System;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class TextEntry
{
    [TextArea] public string text;
    public TextCondition condition;
    //public UnityEvent onTextComplete;
}
