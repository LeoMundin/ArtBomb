using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageOnCollision : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Hit");

        Health colHealth = other.gameObject.GetComponent<Health>();

        if (colHealth != null)
        {
            colHealth.TakeDamage(1);
            Debug.Log("Hit");
        }
    }

}
