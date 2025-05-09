using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuardStunVFX : MonoBehaviour
{
    //This value should be equal to the amount of time that the guard is stunned for
    [SerializeField] int guardStunDuration;
    void Start()
    {
        Debug.Log("Destroying stun effect");
        Destroy(gameObject, guardStunDuration);
    }
}
