using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecurityCamController : MonoBehaviour
{
    



    // Update is called once per frame
    void Update()
    {
        //if (turnStateManager.isActive)
        //{
        //    OnScan();
        //    // Finnishes turn
            
            
        //}
    }


    public void EndTurn()
    {
        
        GamaManagerSingleton.Instance.gameObject.GetComponent<TurnManager>().OnProgressTurnOrder();
    }


 
}
