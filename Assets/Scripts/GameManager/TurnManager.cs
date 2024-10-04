using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TurnManager : MonoBehaviour
{

    #region Variables

    public enum Entity
    {
        Player,
        Enemy,
        AmogUs
    }

    [SerializeField] private Entity[] turnOrder;
    [SerializeField] private Text currentEntityUI;
        
    public int turnIndex;

    public Entity activeEntity;



    #endregion

    private void Update()
    {

        activeEntity = turnOrder[turnIndex];

        // Updates UI
        currentEntityUI.text = activeEntity.ToString();

    }

    public void OnProgressTurnOrder()
    {

        // loops through turn order, reseting the order when reaching the end of the array
        turnIndex++;
        if (turnIndex > turnOrder.Length - 1) turnIndex = 0;

    }


}
