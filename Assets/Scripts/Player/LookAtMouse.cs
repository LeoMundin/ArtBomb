using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtMouse : MonoBehaviour
{
    [SerializeField] Rigidbody rb;

    Vector2 mousePos;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

    }

    private void FixedUpdate()
    {
        Vector2 lookDir = mousePos - new Vector2(rb.position.x, rb.position.y);
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;
        rb.rotation = new Quaternion(angle, 0f, 0f, 0f).normalized;
    }
}
