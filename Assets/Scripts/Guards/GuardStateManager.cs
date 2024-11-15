using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class GuardStateManager : MonoBehaviour
{
    #region Variables 


    #region States

    public GuardBaseState currentState;

    public GuardPatrolState patrolState;
    public GuardSearchState searchState;

    #endregion

    #endregion


    void Awake()
    {


        currentState = patrolState;

    }


    protected virtual void Update()
    {
        currentState.UpdateState(this);


    }


    public void SwitchState(GuardBaseState state)
    {
        currentState = state;
        currentState.EnterState(this);
    }


}
