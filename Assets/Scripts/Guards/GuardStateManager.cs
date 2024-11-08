using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class GuardStateManager : StateManager
{
    #region Variables 


    #region States

    public GuardPatrolState patrolState;

    #endregion

    #endregion

    void Awake()
    {

        // Error checking for if the states have not been added
        if (!(patrolState = this.GetComponent<GuardPatrolState>()))
            Debug.LogError(string.Format("{0} is not attached to {1} please add this component.", "Move State", this.gameObject.name));

        currentState = patrolState;

    }

}
