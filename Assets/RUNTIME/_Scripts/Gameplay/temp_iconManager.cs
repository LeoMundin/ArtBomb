using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;

public class temp_iconManager : MonoBehaviour
{

    public GameObject rattleBorder;
    public GameObject fireBorder;
    public GameObject gunBorder;
    public PlayerStateManager stateManager;

    // Update is called once per frame
    void Update()
    {
        Debug.Log(stateManager.currentState);

        switch (stateManager.currentState)
        {
            case PlayerIdleState:
                // code block
                fireBorder.SetActive(false);
                rattleBorder.SetActive(false);
                gunBorder.SetActive(false);
                break;
            case PlayerDefaceState:
                // code block
                fireBorder.SetActive(false);
                rattleBorder.SetActive(true);
                gunBorder.SetActive(false);
                break;
            case PlayerBombState:
                // code block
                fireBorder.SetActive(true);
                rattleBorder.SetActive(false);
                gunBorder.SetActive(false);
                break;
            case PlayerGunState:
                // code block
                fireBorder.SetActive(false);
                rattleBorder.SetActive(false);

                gunBorder.SetActive(true);
                break;
        }
    }
}
