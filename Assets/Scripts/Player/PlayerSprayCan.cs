using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class PlayerSprayCan : MonoBehaviour
{
    #region Variables

    private PlayerInput input;

    [SerializeField] private LayerMask mask;
    [SerializeField] private float sprayRadius = 3f;

    [SerializeField] private GameObject sprayEffect;

    #endregion


    void Awake()
    {

        input = new PlayerInput();

        Cursor.lockState = CursorLockMode.Confined;


    }

    private void Update()
    {
        OnSprayCan();
    }

    public void OnSprayCan()
    {
        Vector3 mousePos = input.Player.Cursor.ReadValue<Vector2>();

        // casts ray from camera near plane, to mouse pos along the cameras frustum (its perspective lines)
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, mask) )
        {
            if (input.Player.Select.IsPressed() && Physics.CheckSphere(transform.position, sprayRadius, mask))
            {
                transform.LookAt(hit.point);
                Instantiate(sprayEffect, new Vector3(transform.position.x + -0.5f, transform.position.y + 0.5f, transform.position.z), transform.rotation);
                Destroy(hit.collider.gameObject, 1);
                Debug.Log(hit.collider.name);    

            }
            
        }

        


    }

    void OnDrawGizmosSelected()
    {
        // Draw a yellow sphere at the transform's position
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sprayRadius);
    }

    

    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();

    }
}
