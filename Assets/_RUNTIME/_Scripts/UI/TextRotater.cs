using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextRotater : MonoBehaviour
{
    Camera mainCam;

    void Start()
    {
        mainCam = Camera.main.GetComponent<Camera>();
    }

    //Rotates the text toward the camera around the Y-axis
    void Update()
    {
        Vector3 direction = mainCam.transform.position - transform.position;
        direction.y = 0;
        transform.forward = direction.normalized;
    }
}
