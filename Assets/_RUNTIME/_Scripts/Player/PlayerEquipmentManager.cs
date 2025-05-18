using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;

public class PlayerEquipmentManager : MonoBehaviour
{

    #region Variables

    /// <summary>
    /// An object containing a gameobject for an equipped and unequpped tool
    /// </summary>
    [Serializable]
    public struct equipmentSlot
    {
        public GameObject equippedObject;
        public GameObject unequippedObject;
    }

    // Equpment slots for each tool.
    [SerializeField] private equipmentSlot defaceEquipment;
    [SerializeField] private equipmentSlot bombEquipment;
    [SerializeField] private equipmentSlot gunEquipment;

    #endregion


    /// <summary>
    /// Enables and disables certain equipment groups depending on the parsed player state.
    /// </summary>
    /// <param name="state">The state the player is in</param>
    public void SelectTools(PlayerBaseState state)
    {
        switch (state)
        {
            case PlayerDefaceState:
                ToggleEquipment(true, defaceEquipment);

                ToggleEquipment(false, bombEquipment);
                ToggleEquipment(false, gunEquipment);
                break;

            case PlayerBombState:
                ToggleEquipment(true, bombEquipment);

                ToggleEquipment(false, defaceEquipment);
                ToggleEquipment(false, gunEquipment);
                break;

            case PlayerGunState:
                ToggleEquipment(true, gunEquipment);

                ToggleEquipment(false, bombEquipment);
                ToggleEquipment(false, defaceEquipment);
                break;

            default:
                ToggleEquipment(false, defaceEquipment);
                ToggleEquipment(false, bombEquipment);
                ToggleEquipment(false, gunEquipment);
                break;

        }
    }

    /// <summary>
    /// Toggles the variables inside the equipment struct to be the inverse of eachother
    /// </summary>
    /// <param name="equippedObjectFlag">The state the equipped object will be in</param>
    /// <param name="equipment">the equipment slot that needs toggling</param>
    private void ToggleEquipment(bool equippedObjectFlag, equipmentSlot equipment)
    {
        equipment.equippedObject.SetActive(equippedObjectFlag);
        equipment.unequippedObject.SetActive(!equippedObjectFlag);
    }
}
