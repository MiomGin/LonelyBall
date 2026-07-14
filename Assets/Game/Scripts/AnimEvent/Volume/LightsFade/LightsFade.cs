using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class LightsFade : MonoBehaviour
{
    public UnityEvent doneFadeIn;
    public UnityEvent doneFadeOut;
    public UnityEvent doneFadeBack;
    public UnityEvent doneFadeMenu;

    // 以下两个函数都通过 Unity Inspection 拖拽的 Event 调用
    public void DoneFadeIn()
    {
        doneFadeIn?.Invoke();
    }

    public void DoneFadeOut()
    {
        doneFadeOut?.Invoke();
    }

    public void DoneFadeBack()
    {
        doneFadeBack?.Invoke();
    }

    public void DoneFadeMenu()
    {
        doneFadeMenu?.Invoke();
    }




}
