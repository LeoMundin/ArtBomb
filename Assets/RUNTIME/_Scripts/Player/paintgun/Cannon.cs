using UnityEngine;

public class Cannon : MonoBehaviour 
{
    [SerializeField] private Projection projection;

    private void Update() 
    {
        HandleControls();
        // follows the barrel to make sure the trajectory is correct
        projection.SimulateTrajectory(_ballPrefab, _ballSpawn.position, _ballSpawn.forward * _force);
    }

    #region Handle Controls

    // all the referemces that need to be changed on the cannon in unity
    [SerializeField] private GameObject _ballPrefab;
    [SerializeField] private float _force = 20;
    [SerializeField] private Transform _ballSpawn;
    [SerializeField] private Transform _barrelPivot;
    [SerializeField] private float _rotateSpeed = 30;
    [SerializeField] private ParticleSystem _launchParticles;

    /// <summary>
    /// maths to be able to pivot and rotate the barrle
    /// most likely will be changed in futre
    /// </summary>
    private void HandleControls() {
        if (Input.GetKey(KeyCode.S)) _barrelPivot.Rotate(Vector3.right * _rotateSpeed * Time.deltaTime);
        else if (Input.GetKey(KeyCode.W)) _barrelPivot.Rotate(Vector3.left * _rotateSpeed * Time.deltaTime);

        if (Input.GetKey(KeyCode.A)) {
            transform.Rotate(Vector3.down * _rotateSpeed * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.D)) {
            transform.Rotate(Vector3.up * _rotateSpeed * Time.deltaTime);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            var spawned = Instantiate(_ballPrefab, _ballSpawn.position, _ballSpawn.rotation);

            spawned.GetComponent<Bomb>().Init(_ballSpawn.forward * _force, false);
            _launchParticles.Play();
        }
    }

    #endregion
}