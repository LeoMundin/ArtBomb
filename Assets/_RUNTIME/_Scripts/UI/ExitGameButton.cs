using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExitGameButton : MonoBehaviour
{
    public void CloseGame()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }
}