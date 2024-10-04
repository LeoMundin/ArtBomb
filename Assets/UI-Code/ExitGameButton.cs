using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExitGameButton : MonoBehaviour
{

    [SerializeField] Button button;

    void Start()
    {
        //gets on click from button in the Serialize Field
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(CloseGame);
        }
    }

    public void CloseGame()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }
}