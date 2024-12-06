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
        ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Physics.Raycast(ray, out hit);

        MousePoint = new Vector3(hit.point.x, transform.position.y, hit.point.z);

        StartCoroutine(lookTowards());
    }

    private IEnumerator lookTowards()
    {
        Quaternion lookRotation = Quaternion.LookRotation(MousePoint - transform.position);
        lookRotation = Quaternion.Euler(transform.rotation.eulerAngles.x, lookRotation.eulerAngles.y, transform.rotation.eulerAngles.z);

        float time = 0;

        while (time < 1)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, time);

            time += Time.deltaTime * speed;

            yield return null;
        }
    }
}
