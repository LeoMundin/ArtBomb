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
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, _pm._interactRange, _mask);
            foreach (Collider collider in hitColliders)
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
