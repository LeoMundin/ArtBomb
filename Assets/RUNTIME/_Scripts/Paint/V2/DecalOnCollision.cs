using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class DecalOnCollision : MonoBehaviour
{

    public GameObject splatDecal;
    public ParticleSystem part;
    public List<ParticleCollisionEvent> collisionEvents;

    private void Start()
    {
        part = GetComponent<ParticleSystem>();
        collisionEvents = new List<ParticleCollisionEvent>();
    }

    private void OnParticleCollision(GameObject other)
    {

        part.GetCollisionEvents(other, collisionEvents);

        Instantiate(splatDecal, collisionEvents[0].intersection, Quaternion.identity);
    }
}
