using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MainMenuEvent : MonoBehaviour
{
    private bool enterPressed;
    public UnityEvent onEnterPressed;
    // Start is called before the first frame update
    void Start()
    {
        enterPressed = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) && !enterPressed)
        {
            //enterPressed = true;
            onEnterPressed?.Invoke();
        }
    }
}
