using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class PlayerStateManager : MonoBehaviour
{
    #region Variables 

    private PlayerInput input;

    #region States


    public PlayerBaseState currentState;

    public PlayerMoveState moveState;
    //public PlayerIdleState idleState = new PlayerIdleState();
    public PlayerDefaceState defaceState;
    public PlayerBombState bombState;

    #endregion

    #endregion

    void Awake()
    {
        // Error checking for if the states have not been added
        if (!(moveState = this.GetComponent<PlayerMoveState>()))
            Debug.LogError(string.Format("{0} is not attached to {1} please add this component.", "Move State", this.gameObject.name));
        if (!(defaceState = this.GetComponent<PlayerDefaceState>()))
            Debug.LogError(string.Format("{0} is not attached to {1} please add this component.", "Deface State", this.gameObject.name));
        if (!(bombState = this.GetComponent<PlayerBombState>()))
            Debug.LogError(string.Format("{0} is not attached to {1} please add this component.", "Bomb State", this.gameObject.name));


        currentState = moveState;

        input = new PlayerInput();


    }


    protected virtual void Update()
    {
        currentState.UpdateState(this);


    }


    public void SwitchState(PlayerBaseState state)
    {
        currentState = state;
        currentState.EnterState(this);
    }

    private void OnEnable()
    {
        input.Enable();
        input.Player.Move.performed += ctx => currentState = moveState;
        input.Player.SprayCan.performed += ctx => currentState = defaceState;
        input.Player.Bomb.performed += ctx => currentState = bombState;
    }

    private void OnDisable()
    {
        input.Disable();
        input.Player.Move.performed -= ctx => currentState = moveState;
        input.Player.SprayCan.performed -= ctx => currentState = defaceState;
        input.Player.Bomb.performed -= ctx => currentState = bombState;


    }

}
