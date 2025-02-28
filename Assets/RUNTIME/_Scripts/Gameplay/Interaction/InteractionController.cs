using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InteractionController : MonoBehaviour
{
    private LayerMask _mask;
    private Collider LastCollider;
    private Canvas paintingDesc;
    [HideInInspector] public PlayerStateManager _pm;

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

            if (_pm.input.Player.Interact.WasPerformedThisFrame() && hitColliders[0].gameObject.GetComponent<InteractBase>() != null)
            {
                hitColliders[0].gameObject.GetComponent<InteractBase>().OnInteract();

                if (hitColliders[0].GetComponentInChildren<Canvas>() != null)
                {
                    paintingDesc = hitColliders[0].GetComponentInChildren<Canvas>();
                    Debug.Log(paintingDesc.gameObject);
                }
            }
        }

        //Disables interact text when player moves away from object
        if (hitColliders.Length == 0 && LastCollider != null) 
        {
            LastCollider.GetComponentInChildren<TextMeshPro>().enabled = false;

            if (paintingDesc != null)
            {
                InteractBase paintInteract = paintingDesc.gameObject.transform.parent.gameObject.GetComponent<InteractBase>();
                paintInteract.isInteracted = false;
                paintingDesc.gameObject.SetActive(false);
            }
        }
    }
}
