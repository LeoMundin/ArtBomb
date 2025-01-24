using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PaintCollision : MonoBehaviour
{
    private ParticleSystem particleSystem;
    public List<ParticleCollisionEvent> collisionEvents;

    void Start()
    {
        particleSystem = GetComponent<ParticleSystem>();
        collisionEvents = new List<ParticleCollisionEvent>();
    }

    void OnParticleCollision(GameObject other)
    {

        particleSystem.GetCollisionEvents(other, collisionEvents);

        // the direction from where the ball is, to where it hit
        Vector3 pullDir = collisionEvents[0].intersection - collisionEvents[0].velocity;


        // Gets a refernce to the paintable surface for it to then be painted on
        PaintableSurface paintableSurface = other.GetComponent<PaintableSurface>();
        RaycastHit hit;
        if (paintableSurface != null && Physics.Raycast(transform.position, -pullDir, out hit, 5f))
        {


            Debug.Log(collisionEvents[0].intersection);

            // Paint the surface at the point the particle hit.
            paintableSurface.Paint(hit.textureCoord, .05f, Color.red);

        }


    }
}
