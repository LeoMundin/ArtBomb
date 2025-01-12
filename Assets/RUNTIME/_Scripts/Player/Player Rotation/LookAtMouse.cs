using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class LookAtMouse : MonoBehaviour
{
    
    Vector3 MousePoint;
    [SerializeField] float speed;
    Ray ray;
    RaycastHit hit;

    void Update()
    {
     
        MouseLookAt();
    }

    private void MouseLookAt()
    {
        ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Physics.Raycast(ray, out hit);

        MousePoint = new Vector3(hit.point.x, transform.position.y, hit.point.z);

        transform.LookAt(MousePoint);
    }


}
