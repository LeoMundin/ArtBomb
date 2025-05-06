using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunAmmoPickup : InteractBase
{
    #region Variables

    [SerializeField] private int AMMO_PICKUP_VALUE = 2;
    [SerializeField] private bool infinite;

    #endregion

    public override void OnInteract()
    {
        IncreaseGunAmmo();

        AudioManager_.instance.PlayOneShot(FMODEvents.instance.AmmoPickUp, transform.position);

        if (!infinite)
        {
            Destroy(gameObject);
        }
    }

    /// <summary> 
    /// it increases the ammo by the pick up and ui value above
    /// </summary>
    private void IncreaseGunAmmo()
    {
        PlayerStateManager pm = PlayerSingleton.Instance.gameObject.GetComponent<PlayerStateManager>();

        pm._ammoCount += AMMO_PICKUP_VALUE;
        pm._ammoCountTextUI.text = pm._ammoCount.ToString();
    }
}
