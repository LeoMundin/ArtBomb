using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;
using static UnityEngine.ParticleSystem;

public class ParticleGun : MonoBehaviour
{

    #region Global Variables

    private PlayerInput input;
    private Vector2 mousePos;
    private bool onCooldown = false;

    // --------------------------------- //

    [Header("Paint Settings")]

    [Tooltip("Particle being fired")]
    [SerializeField] private GameObject particleObj;

    [SerializeField] private Color sprayColour;

    [Tooltip("How wide the spray of particles"), Range(0f, 5f)]
    [SerializeField] private float sprayRadius = 2f;

    [Tooltip("How hard the particles are fired"), Range(0.1f, 2f)]
    [SerializeField] private float sprayPressure = 1f;

    [Tooltip("The higher the quality of the nozzle, the tighter the spray on the canister"), Range(0.1f, 100f)]
    [SerializeField] private float nozzleQuality = 5f;

    // --------------------------------- //

    [Header("Particle Settings")]

    [Tooltip("The amount of particles being fired")]
    [SerializeField] private int particleDensity;

    [Tooltip("How large, the largest particle can be"), Range(0.1f, 2f)]
    [SerializeField] private float maxParticleSize = 1f;

    [Tooltip("How long the cooldown lasts, between each input press")]
    [SerializeField] private float cooldown = 0.5f;

    #endregion



    void Awake()
    {
        input = new PlayerInput();
    }


    private void LateUpdate()
    {
        // Updates the settings for the particles on late frame so the painiting can be adjusted in real time.
        particleObj.GetComponent<PaintParticle>().paintColour = sprayColour;
        particleObj.GetComponent<PaintParticle>().maxSize = maxParticleSize;
    }


    /// <summary>
    /// Fires particles towards the mouse pos when called
    /// </summary>
    private void FireParticle()
    {

        if (!onCooldown) 
        {

            // Draws a ray from the camera pos to the mouse pos and checks for any collision.
            Ray ray = Camera.main.ScreenPointToRay(mousePos);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit,Mathf.Infinity))
            {

                InstatiateParticle(hit.point);

                // Starts the cooldown timer.
                StartCoroutine(Cooldown());

            }

        }

    }


    /// <summary>
    /// Spawns as many particles as needed, firing them towards the mouse pos in a slight spread.
    /// </summary>
    /// <param name="target"> The target which the particles are being fired at </param>
    private void InstatiateParticle(Vector3 target)
    {   

        for (int i = 0; i < particleDensity; i++)
        {

            var obj = Instantiate(particleObj, transform.position, Quaternion.identity);

            // A random speed is calculated with the spray pressure as the max and the spray pressure divided by the nozzle degridation as a minimum value.
            float speed = Random.Range(sprayPressure - sprayPressure / nozzleQuality, sprayPressure);

            // Creates a random direction for the ball to be fired in, calculating all directions within a given radius
            float randX = Random.Range(target.x - sprayRadius, target.x + sprayRadius);
            float randY = Random.Range(target.y - sprayRadius, target.y + sprayRadius);
            Vector3 direction = new Vector3(randX, randY, target.z) - transform.position;

            obj.GetComponent<Rigidbody>().AddForce(direction * speed, ForceMode.Impulse);

        }

    }


    private IEnumerator Cooldown()
    {

        onCooldown = true;

        yield return new WaitForSeconds(cooldown);

        onCooldown = false;

    }



    #region Unity Input Handling

    private void OnEnable()
    {
        input.Enable();
        input.Player.Cursor.performed += ctx => mousePos = ctx.ReadValue<Vector2>();
        input.Player.Fire.performed += ctx => FireParticle();
    }

    private void OnDisable()
    {
        input.Disable();
        input.Player.Cursor.performed -= ctx => mousePos = ctx.ReadValue<Vector2>();
        input.Player.Fire.performed -= ctx => FireParticle();

    }

    #endregion

}
