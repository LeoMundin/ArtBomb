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

    [SerializeField] int speed;

    void Update()
    {
        mousePos = Input.mousePosition;
        mousePos.z = mousePos.y;
        mousePos.y = 0;

        worldPosition = Camera.main.ScreenToWorldPoint(mousePos);

        Vector3 lookDirection = Vector3.RotateTowards(transform.forward, mousePos, speed * Time.deltaTime, 0);
        transform.rotation = Quaternion.LookRotation(lookDirection);
    }
}
