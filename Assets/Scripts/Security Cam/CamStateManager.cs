using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class CamStateManager : MonoBehaviour
{
    #region Variables 

    // Bit sketch
    [HideInInspector] public static CamStateManager instance = new CamStateManager();


    #region States

    public CamBaseState currentState;

    public CamScanState _scanState;

    #endregion
    #endregion


    private void Awake()
    {

        if(!(_scanState = this.GetComponent<CamScanState>()))
            Debug.LogError(string.Format("{0} is not attached to {1} please add this component.","Scan State", this.gameObject.name));
        

        currentState = _scanState;

    }



    protected virtual void Update()
    {
        currentState.UpdateState(this);


    }


    public void SwitchState(CamBaseState state)
    {
        currentState = state;
        currentState.EnterState(this);
    }


}
