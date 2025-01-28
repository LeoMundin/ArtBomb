using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;
using UnityEngine.UIElements.Experimental;

public class PaintParticle : MonoBehaviour
{

    #region Global Variables

    [Tooltip("How sticky the particle is, adjusting how slowly it moves on a surface"),Range(2, 0)]
    [SerializeField]private float viscosity = 1;
    [SerializeField] private float particleScaleFactor = 0.008f ;

    [HideInInspector] public Color paintColour = Color.white;
    [HideInInspector] public float maxSize;

    private Rigidbody rb;
    private float finalSize;
    private float paintVolume;

    #endregion

    private void Awake()
    {

        maxSize = transform.localScale.x;

        rb = GetComponent<Rigidbody>(); 

        gameObject.GetComponent<Renderer>().material.color = paintColour;

        // the final size of the particle, randomly picked between the max size set and a quarter of its value for variety
        finalSize = Random.Range(maxSize / 2, maxSize);

        // Square cube law, treating mass as volume. X factor of scale componemnt is arbitary any value of scale will do as they're all equal
        paintVolume = rb.mass * Mathf.Pow((finalSize / gameObject.transform.localScale.x), 3);

        // Updates the objects scale to fit the size of the particle.
        gameObject.transform.localScale = new Vector3(finalSize, finalSize, finalSize);


        Destroy(gameObject, 20f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        this.GetComponent<Renderer>().enabled = false;
        
    }

    /// <summary>
    /// Handles collisions for the particle.
    /// Applies drag to the particle and sticks it to the surface of the object.
    /// Paints on the objects texture at the point it hit.
    /// </summary>
    /// <param name="collision">Object being hit</param>
    private void OnCollisionStay(Collision collision)
    {

        #region Viscous Physics

        Vector3 contactPoint = collision.GetContact(0).point;

        // the direction from where the ball is, to where it hit
        Vector3 pullDir = transform.position - contactPoint;

        // A force pulling in the opposite direction of its velocity, offset slightly by the pull direction
        Vector3 movementDir = (-(pullDir * 2) + -rb.velocity).normalized; ;

        // adds force in the direction of the pull, with more "viscos" objects sticking more
        rb.AddForce(movementDir * viscosity, ForceMode.Impulse);

        #endregion


        // Gets a refernce to the paintable surface for it to then be painted on
        PaintableSurface paintableSurface = collision.gameObject.GetComponent<PaintableSurface>();
        RaycastHit hit;
        if ( paintableSurface != null && Physics.Raycast(transform.position, -pullDir, out hit, 5f))
        {

            // Size of the paint is equal to its volume * by a suitable scale factor
            float paintSize = (float)(paintVolume * particleScaleFactor);

            // Paint the surface at the point the particle hit.
            paintableSurface.Paint(hit.textureCoord, paintSize, paintColour);
            
            // Slowly removes volume as it drips down the surface
            paintVolume -= 0.001f;
            if (paintVolume < 0) Destroy(gameObject);

        }

    }


}
