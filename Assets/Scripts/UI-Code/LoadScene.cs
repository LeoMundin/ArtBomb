using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScene : MonoBehaviour
{
    [SerializeField] private string sceneName;

    [SerializeField] private GameObject loadingScreen; //Assign in inspector

    public void LoadNewScene()
    {
        loadingScreen.SetActive(true);
        SceneManager.LoadScene(sceneName);
        Debug.Log("Scene Loaded: " + sceneName);
    }

}

