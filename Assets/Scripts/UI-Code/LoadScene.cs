using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScene : MonoBehaviour
{
    [SerializeField] private string sceneName; //Assign in inspector

    [SerializeField] private GameObject loadingScreen;

    //private void Awake()
    //{
    //    loadingScreen = GameObject.FindGameObjectWithTag("LoadScreen");
    //}


    public void LoadNewScene()
    {
        //loadingScreen.SetActive(true);
        Debug.Log("It works?");
        SceneManager.LoadScene(sceneName);
        Debug.Log("Scene Loaded: " + sceneName);
    }

}

