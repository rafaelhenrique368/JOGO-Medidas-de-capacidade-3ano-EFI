using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;

public class ButtonPress : MonoBehaviour
{
    private bool pressing;
   [SerializeField] Action_ action;

    void OnMouseDown()
    {
        pressing = true;
    }
    void OnMouseUp()
    {
        pressing=false;
    }
    public void Update()
    {
        if (pressing)
        {
            action.Execute();
        }
    }


}