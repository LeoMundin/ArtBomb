using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enableloading : MonoBehaviour
{
    [SerializeField] GameObject LoadingScene;
    void Start()
    {
        LoadingScene.SetActive(false);
    }


}
