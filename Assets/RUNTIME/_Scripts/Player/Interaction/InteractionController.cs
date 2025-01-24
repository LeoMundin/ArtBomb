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
        _mask = LayerMask.GetMask("Interactable");
        _pm = FindFirstObjectByType<PlayerStateManager>();
    }

    void Update()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, _pm._interactRange, _mask); //Checks in a sphere around the player for interactable objects
        if (hitColliders.Length > 0) //Check to prevent index being out of bounds of array
        {
            hitColliders[0].GetComponentInChildren<TextMeshPro>().enabled = true;
            LastCollider = hitColliders[0];

            if (Input.GetKeyDown(KeyCode.E) && hitColliders[0].gameObject.GetComponent<InteractBase>() != null)
            {
                hitColliders[0].gameObject.GetComponent<InteractBase>().OnInteract();
            }
        }

        if(hitColliders.Length == 0 && LastCollider != null) //Disables interact text when player moves away from object
        {
            LastCollider.GetComponentInChildren<TextMeshPro>().enabled = false;
        }

    }
}
