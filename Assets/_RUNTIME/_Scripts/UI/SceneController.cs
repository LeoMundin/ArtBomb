using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{

    //Scene to load must be assigned in the reference to this function
    public void LoadScene(string scene)
    {
        Debug.Log("Attempt to load scene");
        SceneManager.LoadScene(scene);
    }

    public void CloseGame()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }
}