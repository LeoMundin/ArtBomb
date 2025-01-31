using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunAmmoPickup : MonoBehaviour
{
    [SerializeField] int newAmmo = 2;
    PlayerSingleton playerSingleton;

    void Start()
    {
        playerSingleton = FindFirstObjectByType<PlayerSingleton>();
    }

    private void OnTriggerEnter()
    {
        playerSingleton.gameObject.GetComponent<PlayerStateManager>()._ammoCount += newAmmo;
        SoundManager.Playsound(SoundType.AmmoPickUp);
        Destroy(gameObject);
    }

}
