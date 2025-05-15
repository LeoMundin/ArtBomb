using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class SceneController : MonoBehaviour
{
    //this is the loading Screen
    [SerializeField] GameObject _loadingScreen;
    [SerializeField] GameObject[] jokes;
    AsyncOperation async;

    //Scene to load must be assigned in the reference to this function
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void Start()
    {
        DontDestroyOnLoad(gameObject.transform);
    }

    public void LoadScene(string scene)
    {
        _loadingScreen.SetActive(true);
        StartCoroutine(DelayLoading(2.5f, scene));
        Debug.Log("Loading coroutine");
    }

    public void EnableLoadingScreen()
    {
        _loadingScreen.SetActive  (true);  
    }

    public void CloseGame()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }

    public void loadDeathScene()
    {
        SceneManager.LoadScene("DEATH_SCENE");
    }

    IEnumerator DelayLoading(float delayTime, string sceneToLoad)
    {
        Debug.Log("coroutine started");


        Debug.Log("starts second scene");
        async = SceneManager.LoadSceneAsync(sceneToLoad);
        async.allowSceneActivation = false;

        // Choses a random joke from an array
        jokes[Random.Range(0, jokes.Length)].SetActive(true);

        yield return new WaitForSeconds(delayTime);



        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneToLoad);
        async.allowSceneActivation = true;
    }
}