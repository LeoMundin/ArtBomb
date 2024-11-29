using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class LookAtMouse : MonoBehaviour
{
    Vector3 mousePos;
    Vector3 worldPosition;
    Vector3 playerForward;

    void Update()
    {
        mousePos = Input.mousePosition;
        worldPosition = Camera.main.ScreenToWorldPoint(mousePos);
        Debug.Log(mousePos);
        
        //rotate from current forward to mouse vector

    }
}
