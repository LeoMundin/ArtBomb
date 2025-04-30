using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BombAmmoPickup : InteractBase
{
    #region Variables

    [SerializeField] private int AMMO_PICKUP_VALUE = 2;
    [SerializeField] private bool infinite;

    #endregion

    public override void OnInteract()
    {
        IncreaseBombAmmo();

        AudioManager_.instance.PlayOneShot(FMODEvents.instance.AmmoPickUp, transform.position);

        if (!infinite)
        {
            Destroy(gameObject);
        }
    }

    /// <summary> 
    /// it increases the ammo by the pick up and ui value above
    /// </summary>
    private void IncreaseBombAmmo() 
    {
        PlayerStateManager pm = PlayerSingleton.Instance.gameObject.GetComponent<PlayerStateManager>();

        pm._bombAmmo += AMMO_PICKUP_VALUE;
        pm._bombAmmoTextUI.text = pm._bombAmmo.ToString();
    }
}
