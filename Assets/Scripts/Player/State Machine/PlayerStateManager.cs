using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class PlayerStateManager : StateManager
{
    #region Variables 

    // Sketchy refernece
    

    [HideInInspector] public PlayerInput input;

    // Behaviours
    public defaceBehaviour defaceBehaviour;


    #region States

    public PlayerMoveState moveState = new PlayerMoveState();
    public PlayerIdleState idleState = new PlayerIdleState();
    public PlayerDefaceState defaceState = new PlayerDefaceState();

    #endregion

    #endregion

    private void Awake()
    {
        input = new PlayerInput();

        currentState = moveState;

        instance = this;

        if (defaceBehaviour == null) defaceBehaviour = this.GetComponent<defaceBehaviour>();

    }


    private void OnEnable()
    {
        input.Enable();
        input.Player.Move.performed += ctx => currentState = moveState;
        input.Player.SprayCan.performed += ctx => currentState = defaceState;
    }

    private void OnDisable()
    {
        input.Disable();
        input.Player.Move.performed -= ctx => currentState = moveState;
        input.Player.SprayCan.performed -= ctx => currentState = defaceState;


    }

}
