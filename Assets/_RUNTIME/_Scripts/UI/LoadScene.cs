using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScene : MonoBehaviour
{
    //Assign in inspector
    [SerializeField] private string sceneName; 

    [SerializeField] private GameObject loadingScreen;

    public void LoadNewScene()
    {
        Debug.Log("Attempt to load scene");
        SceneManager.LoadScene(sceneName);
    }

}

