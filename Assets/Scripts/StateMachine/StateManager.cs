using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class StateManager : MonoBehaviour
{
    #region Variables 

    public TurnManager.Entity _entityType;

    protected TurnManager turnManager;

    #region States

    public BaseState currentState;

    #endregion

    #endregion

    protected void Awake()
    {
        currentState = gameObject.AddComponent<EmptyState>();
    }

    protected virtual void Start()
    {

        turnManager = GameManagerSingleton.Instance.managerObject.GetComponent<TurnManager>();

        turnManager.IncrementEntityTypeTurns(_entityType);

        if (turnManager._activeEntity == _entityType)
        {
            currentState.EnterState(this);
        }

    }


    protected virtual void Update()
    {

        if (turnManager._activeEntity == _entityType)
        { 
            currentState.UpdateState(this);
        }

    }


    public void SwitchState(BaseState state)
    {
        currentState = state;
        currentState.EnterState(this);
    }

    public void PassTurn()
    {
        Debug.Log(gameObject.name + " is passing turn");
        turnManager.OnProgressTurnOrder();
    }

}
