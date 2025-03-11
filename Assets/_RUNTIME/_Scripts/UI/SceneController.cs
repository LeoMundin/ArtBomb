using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    //Assign in inspector
    [SerializeField] private string sceneName; 

    public void LoadScene()
    {
        Debug.Log("Attempt to load scene");
        SceneManager.LoadScene(sceneName);
    }

    public void CloseGame()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }
}