using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletCollision : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<Health>())
        { 
            {
                collision.gameObject.GetComponent<Health>().TakeDamage(1);
            }
        }

        Destroy(gameObject);
    }
}
