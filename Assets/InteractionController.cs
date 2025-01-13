using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InteractionController : MonoBehaviour
{
    private LayerMask _mask;
    public PlayerStateManager _pm;

    void Awake()
    {
        _mask = LayerMask.GetMask("Interactable");
        _pm = FindFirstObjectByType<PlayerStateManager>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, _pm._interactRange, _mask); //Checks in a sphere around the player for interactable objects
            foreach (Collider collider in hitColliders) //Goes through each object hit and finds the first interactable one and runs its interact script
            {
                if (collider.gameObject.GetComponent<InteractBase>() != null)
                {
                    collider.gameObject.GetComponent<InteractBase>().OnInteract();
                    break;
                }
            }
        }
    }


}
