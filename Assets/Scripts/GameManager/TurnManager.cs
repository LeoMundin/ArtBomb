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
        
    private int turnIndex;

    public Entity activeEntity;



    #endregion

    private void Update()
    {

        activeEntity = turnOrder[turnIndex];

        currentEntityUI.text = activeEntity.ToString();

    }

    private void OnProgressTurnOrder()
    {

        // loops through turn order, reseting hte order when reaching the end of the array
        turnIndex++;
        if (turnIndex > turnOrder.Length - 1) turnIndex = 0;

    }


}
