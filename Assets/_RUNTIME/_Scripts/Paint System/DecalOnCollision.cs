using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class DecalOnCollision : MonoBehaviour
{

    [SerializeField] private GameObject[] splatDecals;

    private ParticleSystem particle;
    private List<ParticleCollisionEvent> collisionEvents;

    private void Start()
    {
        particle = GetComponent<ParticleSystem>();
        collisionEvents = new List<ParticleCollisionEvent>();
    }

    private void OnParticleCollision(GameObject other)
    {

        particle.GetCollisionEvents(other, collisionEvents);

        Instantiate(splatDecals[Random.Range(0, splatDecals.Length)], collisionEvents[0].intersection, Quaternion.LookRotation(-collisionEvents[0].normal, Vector3.up));


    }
}
