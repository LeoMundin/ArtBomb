using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlwaysCursor : MonoBehaviour
{

    Rigidbody persistentCursor;

    private void Start()
    {
        persistentCursor = GetComponent<Rigidbody>();
    }
    void Update()
    {
        persistentCursor.position = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.transform.position.z));
    }
}
