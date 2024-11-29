using System.Collections;
using System.Collections.Generic;
using UnityEngine;

interface IInteractable
{
    public void Interact();
}

public class Interactor : MonoBehaviour
{
    public Transform _interactorSource;
    public float _interactRange;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)) 
        {
            Ray r = new Ray(_interactorSource.position, _interactorSource.forward);
            if (Physics.Raycast(r, out RaycastHit hitInfo, _interactRange))
            {
                if (hitInfo.collider.gameObject.TryGetComponent(out IInteractable interactrObj))
                {
                    interactrObj.Interact();
                }
            }
        }
    }
}
