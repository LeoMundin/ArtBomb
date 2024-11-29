using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletCollision : MonoBehaviour
{
    LayerMask mask = LayerMask.GetMask("SecurityCam");

    private void OnCollisionEnter(Collision collision)
    {
        //Create particles here and have them destroy paintings/other stuff

        if (collision.gameObject.layer == mask) //Temporary painting destroy function for testing purposes
        {
            Destroy(collision.gameObject);
        }

        Destroy(gameObject);
    }

}
