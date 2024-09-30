using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PlayerLocomotion : MonoBehaviour
{


    public Transform tartget;
    public LayerMask mask;

    public NavMeshAgent agent;


    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;

        mask = ~mask;


    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mousePos = Input.mousePosition;

        // casts ray from near plane, to mouse pos along the cameras frustum (its perspective lines)
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, mask))
        {
            Debug.DrawRay(hit.point, transform.up * 10, Color.red);

            tartget.position = hit.point;

            if (Input.GetKeyDown(KeyCode.Mouse0))
            {

                agent.SetDestination(hit.point);

            }

        }

    }
}
