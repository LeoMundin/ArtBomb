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
        Debug.Log("collide");
        playerSingleton.gameObject.GetComponent<PlayerStateManager>()._bombAmmo += newAmmo;
        AudioSource clip = gameObject.GetComponent<AudioSource>();
        clip.Play();
        Destroy(gameObject);
    }
}
