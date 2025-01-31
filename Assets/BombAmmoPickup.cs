using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombAmmoPickup : MonoBehaviour
{
    [SerializeField] int newAmmo = 2;
    PlayerSingleton playerSingleton;

    void Start()
    {
        playerSingleton = FindFirstObjectByType<PlayerSingleton>();
    }

    private void OnTriggerEnter()
    {
        playerSingleton.gameObject.GetComponent<PlayerStateManager>()._bombAmmo += newAmmo;
        SoundManager.Playsound(SoundType.AmmoPickUp);
        Destroy(gameObject);
    }
}
