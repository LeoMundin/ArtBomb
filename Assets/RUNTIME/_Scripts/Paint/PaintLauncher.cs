using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PaintLauncher : MonoBehaviour
{

    #region Global Variables

    private bool onCooldown = false;

    // --------------------------------- //

    [Header("Paint Settings")]

    [Tooltip("Particle being fired")]
    [SerializeField] protected GameObject particleObj;

    [SerializeField] protected Color sprayColour;

    [Tooltip("How wide the spray of particles is."), Range(0f, 5f)]
    [SerializeField] protected float sprayRadius = 2f;

    [Tooltip("How fast the particles are fired."), Range(0.1f, 2f)]
    [SerializeField] protected float spraySpeed = 1f;

    [Tooltip("How close the particles spawn next to each. Higher values cause tighter clusters."), Range(0.1f, 100f)]
    [SerializeField] protected float sprayCluster = 5f;

    // --------------------------------- //

    [Header("Particle Settings")]

    [Tooltip("The amount of particles being fired")]
    [SerializeField] protected int particleDensity;

    [Tooltip("How large, the largest particle can be"), Range(0.1f, 2f)]
    [SerializeField] protected float maxParticleSize = 1f;

    [Tooltip("How long the cooldown lasts, between each input press")]
    [SerializeField] protected float cooldown = 0.5f;

    #endregion




    private void LateUpdate()
    {
        // Updates the settings for the particles on late frame so the painiting can be adjusted in real time.
        particleObj.GetComponent<PaintParticle>().paintColour = sprayColour;
        particleObj.GetComponent<PaintParticle>().maxSize = maxParticleSize;
    }


    /// <summary>
    /// Fires particles towards a direction
    /// </summary>
    public virtual void  FireParticle(Ray direction)
    {


        RaycastHit hit;
        if (Physics.Raycast(direction, out hit, Mathf.Infinity) && !onCooldown)
        {

            InstatiateParticle(hit.point);

            // Starts the cooldown timer.
            StartCoroutine(Cooldown());

        }

    }


    /// <summary>
    /// Spawns as many particles as needed, firing them towards the mouse pos in a slight spread.
    /// </summary>
    /// <param name="target"> The target which the particles are being fired at </param>
    protected void InstatiateParticle(Vector3 target)
    {

        for (int i = 0; i < particleDensity; i++)
        {

            var obj = Instantiate(particleObj, transform.position, Quaternion.identity);

            // A random speed is calculated with the spray pressure as the max and the spray pressure divided by the nozzle degridation as a minimum value.
            float speed = Random.Range(spraySpeed - spraySpeed / sprayCluster, spraySpeed);

            // Creates a random direction for the ball to be fired in, calculating all directions within a given radius
            float randX = Random.Range(target.x - sprayRadius, target.x + sprayRadius);
            float randY = Random.Range(target.y - sprayRadius, target.y + sprayRadius);
            Vector3 direction = new Vector3(randX, randY, target.z) - transform.position;

            obj.GetComponent<Rigidbody>().AddForce(direction * speed, ForceMode.Impulse);

        }

    }


    protected IEnumerator Cooldown()
    {

        onCooldown = true;

        yield return new WaitForSeconds(cooldown);

        onCooldown = false;

    }




}
