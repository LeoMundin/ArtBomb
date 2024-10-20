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
    }


    [System.Serializable]
    public struct TurnSlot
    {

        public Entity slotEntity;
        public int numEntities;

        //Constructor (not necessary, but helpful)
        public TurnSlot(Entity slotEntity, int numEntities)
        {
            this.slotEntity = slotEntity;
            this.numEntities = numEntities;
        }
    }


    [SerializeField] private TurnSlot[] turnOrder;
    [SerializeField] private Text currentEntityUI;
        
    public int turnIndex;

    public Entity activeEntity;



    #endregion

    private void Update()
    {

        activeEntity = turnOrder[turnIndex].slotEntity;

        // Updates UI
        currentEntityUI.text = activeEntity.ToString();

    }

    public void OnProgressTurnOrder(Entity entitySlot)
    {

        // loops through turn order, reseting the order when reaching the end of the array
        turnIndex++;
        if (turnIndex > turnOrder.Length - 1) turnIndex = 0;

    }

    
}
