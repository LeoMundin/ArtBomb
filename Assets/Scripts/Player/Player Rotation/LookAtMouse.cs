using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class LookAtMouse : MonoBehaviour
{
    
    [SerializeField] Transform MousePoint;
    [SerializeField] float speed;

    void Update()
    {
        StartCoroutine(lookTowards());
    }

    private IEnumerator lookTowards()
    {
        Quaternion lookRotation = Quaternion.LookRotation(MousePoint.position - transform.position);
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
