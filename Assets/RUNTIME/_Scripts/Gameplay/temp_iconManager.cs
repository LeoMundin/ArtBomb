using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;

public class temp_iconManager : MonoBehaviour
{

    public GameObject rattleBorder;
    public GameObject pathBorder;
    public GameObject fireBorder;
    public GameObject gunBorder;
    public PlayerStateManager stateManager;

    // Update is called once per frame
    void Update()
    {
        switch (stateManager.currentState)
        {
            case PlayerMoveState:
                // code block
                rattleBorder.SetActive(false);
                pathBorder.SetActive(true);
                fireBorder.SetActive(false);
                gunBorder.SetActive(false);
                break;
            case PlayerDefaceState:
                // code block
                rattleBorder.SetActive(true);
                pathBorder.SetActive(false);
                fireBorder.SetActive(false);
                gunBorder.SetActive(false);
                break;
            case PlayerBombState:
                // code block
                fireBorder.SetActive(true);
                rattleBorder.SetActive(false);
                pathBorder.SetActive(false);
                gunBorder.SetActive(false);
                break;
            case PlayerGunState:
                // code block
                fireBorder.SetActive(false);
                rattleBorder.SetActive(false);
                pathBorder.SetActive(false);
                gunBorder.SetActive(true);
                break;
        }
    }
}
