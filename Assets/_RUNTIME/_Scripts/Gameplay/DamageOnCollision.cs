using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageOnCollision : MonoBehaviour
{

    [SerializeField] private float damageAmmount = 0.34f;

    private void OnCollisionEnter(Collision collision)
    {

        Health collisionHealth = collision.gameObject.GetComponent<Health>();

        if (collisionHealth != null && collision.gameObject.tag == "Player")
        {
            collisionHealth.TakeDamage(damageAmmount);
            Debug.Log("Hit");
        }

        Destroy(this.gameObject);
    }

}
