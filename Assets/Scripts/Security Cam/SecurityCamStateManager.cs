using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class SecurityCamStateManager : StateManager
{
    #region Variables 

    // Bit sketch
    [HideInInspector] public static SecurityCamStateManager instance = new SecurityCamStateManager();

    [Header("Scan")]
    public Animator _securityCamAnimatior;

    #region States

    public SecurityCamScanState scanState;

    #endregion
    #endregion


    private void Awake()
    {

        if(!(scanState = this.GetComponent<SecurityCamScanState>()))
            Debug.LogError(string.Format("{0} is not attached to {1} please add this component.","Scan State", this.gameObject.name));
        

        currentState = scanState;

        _securityCamAnimatior = this.GetComponent<Animator>();

    }

    protected void Start()
    {

        turnManager = GameManagerSingleton.Instance.managerObject.GetComponent<TurnManager>();

        if (turnManager.activeEntity == _entityType)
        {
            currentState.EnterState(this);
        }

    }


    protected void Update()
    {

        if (turnManager.activeEntity == _entityType)
        {
            currentState.UpdateState(this);
        }

    }

}
