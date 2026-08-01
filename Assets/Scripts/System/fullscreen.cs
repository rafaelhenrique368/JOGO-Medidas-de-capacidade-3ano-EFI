using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fullscreen : MonoBehaviour
{
    private bool isFullscreen = false;
    void Start()
    {
        isFullscreen = Screen.fullScreen;

    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
        {
            isFullscreen = true;
            Screen.fullScreen = isFullscreen;
        }
    }
    public void clickSai_full()
    {
        isFullscreen = false;
        Screen.fullScreen = isFullscreen;
    }
}
