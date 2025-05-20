using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CutScene : MonoBehaviour
{

    [SerializeField] SceneController SC;
    [SerializeField] string NextScene;

    void Start()
    {
        StartCoroutine(delaysceneloadingt());
        Time.timeScale = 1.0f;
    }



    IEnumerator delaysceneloadingt()
    {
        yield return new WaitForSeconds(16f);
        SC.LoadScene(NextScene);
    }
}
