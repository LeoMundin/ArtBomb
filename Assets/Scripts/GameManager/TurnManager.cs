using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnManager : MonoBehaviour
{

    #region Variables

    public enum Entity
    {
        Player,
        Enemy,
    }

    [SerializeField] private Entity[] turnOrder;

    private int turnIndex;

    public Entity activeEntity;

    #endregion

    private void Update()
    {

        activeEntity = turnOrder[turnIndex];

    }

    private void OnProgressTurnOrder()
    {

        // loops through turn order, reseting hte order when reaching the end of the array
        turnIndex++;
        if (turnIndex > turnOrder.Length - 1) turnIndex = 0;

    }


}
