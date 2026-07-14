using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetBossAnim : MonoBehaviour
{
    public Animator anim;
    public void OnBossIdle()
    {
        anim.SetTrigger("Idle");
    }
}
