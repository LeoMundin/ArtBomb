using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class StateManager : MonoBehaviour
{
    #region Variables 

    [SerializeField] protected TurnManager.Entity _entityType;

    [HideInInspector] public static StateManager instance;

    protected TurnManager turnManager;

    #region States

    public BaseState currentState;

    public BaseState emptyState = new EmptyState();

    #endregion


    #endregion

    protected void Awake()
    {
        currentState = emptyState;

        instance = this;
    }

    protected void Start()
    {

        turnManager = GamaManagerSingleton.Instance.managerObject.GetComponent<TurnManager>();

        if (turnManager.activeEntity == _entityType)
        {
            SwitchState(currentState);
        }

    }


    protected void Update()
    {

        if (turnManager.activeEntity == _entityType)
        {
            Debug.Log(this.name +" entering state" + currentState);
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
        Debug.Log("Passing turn");
        turnManager.OnProgressTurnOrder();
    }

}
