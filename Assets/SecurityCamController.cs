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
        
        GameManagerSingleton.Instance.gameObject.GetComponent<TurnManager>().OnProgressTurnOrder();
    }


 
}
