using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PlayerBombState : PlayerBaseState
{

    #region Variables

    private PlayerInput input;
    private PlayerStateManager StateManager;
    

    public bool destinationSelected;

    [SerializeField] private Projection projection;
    [SerializeField] private Ball _ballPrefab;
    [SerializeField] private float _force = 20;
    [SerializeField] private Transform _ballSpawn;
    [SerializeField] private Transform _barrelPivot;
    [SerializeField] private float _rotateSpeed = 30;
    [SerializeField] private ParticleSystem _launchParticles;

    #endregion

    void Awake()
    {
        input = new PlayerInput();
        StateManager = GetComponent<PlayerStateManager>();
    }

    public override void EnterState(PlayerStateManager manager)
    {

    }

    public override void UpdateState(PlayerStateManager manager)
    {
        HandleControls();
        // follows the barrel to make sure the trajectory is correct
        projection.SimulateTrajectory(_ballPrefab, _ballSpawn.position, _ballSpawn.forward * _force);
    }

    private void HandleControls()
    {
        Vector2 aimInput = input.Player.Aim.ReadValue<Vector2>();
        // flips the axis so up goes up ect
        Vector2 realInput = new Vector2(aimInput.y, -aimInput.x);
        _barrelPivot.Rotate(-realInput * _rotateSpeed * Time.deltaTime);
    }

    public void OnFire() 
    {
        var spawned = Instantiate(_ballPrefab, _ballSpawn.position, _ballSpawn.rotation);

        spawned.Init(_ballSpawn.forward * _force, false);
        _launchParticles.Play();
    }

    private void OnEnable()
    {
        input.Enable();
        input.Player.Fire.performed += ctx => OnFire();
    }

    private void OnDisable()
    {
        input.Disable();
        input.Player.Fire.performed -= ctx => OnFire();
    }
}
