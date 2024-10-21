using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class SecurityCamStateManager : StateManager
{
    #region Variables 

    // Bit sketch
    [HideInInspector] public static SecurityCamStateManager instance = new SecurityCamStateManager();


    #region States

    public SecurityCamScanState _scanState;

    #endregion
    #endregion


    private void Awake()
    {

        if(!(_scanState = this.GetComponent<SecurityCamScanState>()))
            Debug.LogError(string.Format("{0} is not attached to {1} please add this component.","Scan State", this.gameObject.name));
        

        currentState = _scanState;

    }

}
