using UnityEngine;

public class Cannon : MonoBehaviour 
{
    [SerializeField] private Projection projection;

    private void Update() 
    {
        HandleControls();
        // follows the barrel to make sure the trajectory is correct
        projection.SimulateTrajectory(ballPrefab, ballSpawn.position, ballSpawn.forward * _force);
    }

    #region Handle Controls

    // all the referemces that need to be changed on the cannon in unity
    [SerializeField] private Ball ballPrefab;
    [SerializeField] private float _force = 20;
    [SerializeField] private Transform ballSpawn;
    [SerializeField] private Transform barrelPivot;
    [SerializeField] private float _rotateSpeed = 30;
    [SerializeField] private Transform leftWheel, rightWheel;
    [SerializeField] private ParticleSystem launchParticles;

    /// <summary>
    /// maths to be able to pivot and rotate the barrle
    /// most likely will be changed in futre
    /// </summary>
    private void HandleControls() {
        if (Input.GetKey(KeyCode.S)) barrelPivot.Rotate(Vector3.right * _rotateSpeed * Time.deltaTime);
        else if (Input.GetKey(KeyCode.W)) barrelPivot.Rotate(Vector3.left * _rotateSpeed * Time.deltaTime);

        if (Input.GetKey(KeyCode.A)) {
            transform.Rotate(Vector3.down * _rotateSpeed * Time.deltaTime);
            leftWheel.Rotate(Vector3.forward * _rotateSpeed * Time.deltaTime);
            rightWheel.Rotate(Vector3.back * _rotateSpeed * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.D)) {
            transform.Rotate(Vector3.up * _rotateSpeed * Time.deltaTime);
            leftWheel.Rotate(Vector3.back * _rotateSpeed * 1.5f * Time.deltaTime);
            rightWheel.Rotate(Vector3.forward * _rotateSpeed * 1.5f * Time.deltaTime);
        }

        if (Input.GetKeyDown(KeyCode.Space)) {
            var spawned = Instantiate(ballPrefab, ballSpawn.position, ballSpawn.rotation);

            spawned.Init(ballSpawn.forward * _force, false);
            launchParticles.Play();
        }
    }

    #endregion
}