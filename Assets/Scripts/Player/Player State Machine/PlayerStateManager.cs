using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class PlayerStateManager : MonoBehaviour
{
    #region Variables 

    #region States

    public Player_BaseState currentState;

    public PlayerMoveState moveState = new PlayerMoveState();
    PlayerIdleState idleState = new PlayerIdleState();
    PlayerSprayState sprayState = new PlayerSprayState();

    #endregion

    private TurnManager turnManager;
    private PlayerInput input;

    #endregion

    private void Awake()
    {
        input = new PlayerInput();
    }

    void Start()
    {

        currentState = moveState;

        turnManager = GamaManagerSingleton.Instance.managerObject.GetComponent<TurnManager>();


        if (turnManager.activeEntity == TurnManager.Entity.Player)
        {
            currentState.StartState(this);
        }

    }


    void Update()
    {
        Debug.Log(turnManager.activeEntity);

        if(turnManager.activeEntity == TurnManager.Entity.Player)
        {
            currentState.UpdateState(this);
        }

    }


    private void OnEnable()
    {
        input.Enable();
        input.Player.Move.performed += ctx => currentState = moveState;
        input.Player.SprayCan.performed += ctx => currentState = sprayState;
    }

    private void OnDisable()
    {
        input.Disable();
        input.Player.Move.performed -= ctx => currentState = moveState;
        input.Player.SprayCan.performed -= ctx => currentState = sprayState;


    }



}
