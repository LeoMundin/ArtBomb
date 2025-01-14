using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletCollision : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        //Create particles here and have them destroy paintings/other stuff
        if (collision.gameObject.GetComponent<Health>())
        { //Temporary painting destroy function for testing purposes
            {
                collision.gameObject.GetComponent<Health>().TakeDamage(1);
            }

        }
    }
}
