using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InteractionController : MonoBehaviour
{
    private LayerMask _mask;
    private Collider LastCollider;
    public PlayerStateManager _pm;

    void Awake()
    {
        _mask = LayerMask.GetMask("Interactable", "SecurityCam");
        _pm = FindFirstObjectByType<PlayerStateManager>();
    }

    void Update()
    {
        //Checks in a sphere around the player for interactable objects
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, _pm._interactRange, _mask); 
        
        //Check to prevent index being out of bounds of array
        if (hitColliders.Length > 0 && hitColliders[0].GetComponent<InteractBase>() != null) 
        {
            hitColliders[0].GetComponentInChildren<TextMeshPro>().enabled = true;
            LastCollider = hitColliders[0];

            if (Input.GetKeyDown(KeyCode.F) && hitColliders[0].gameObject.GetComponent<InteractBase>() != null)
            {
                hitColliders[0].gameObject.GetComponent<InteractBase>().OnInteract();
            }
        }

        //Disables interact text when player moves away from object
        if (hitColliders.Length == 0 && LastCollider != null) 
        {
            LastCollider.GetComponentInChildren<TextMeshPro>().enabled = false;
        }
    }
}
