using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class InteractBase : MonoBehaviour 
{
    [HideInInspector] public bool isInteracted;

    public abstract void OnInteract();
}
