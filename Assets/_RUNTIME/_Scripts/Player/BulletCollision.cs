using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletCollision : MonoBehaviour
{

    [SerializeField] private GameObject[] splatDecals;


    private void OnCollisionEnter(Collision collision)
    {
        if(collision.collider.tag != "Player")
        {
            if (collision.gameObject.GetComponent<Health>())
            {
                collision.gameObject.GetComponent<Health>().TakeDamage(1);
            }

            Instantiate(splatDecals[Random.Range(0, splatDecals.Length)], collision.contacts[0].point, Quaternion.LookRotation(-collision.contacts[0].normal, Vector3.up));
            Destroy(gameObject);
        }
    }
}
