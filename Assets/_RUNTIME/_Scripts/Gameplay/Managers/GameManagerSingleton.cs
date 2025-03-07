using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManagerSingleton : MonoBehaviour
{
    public static GameManagerSingleton Instance { get; private set; }

    public GameObject managerObject;

    private void Awake()
    {
        // If there is an instance, and it's not me, delete myself.
        managerObject = GetComponent<GameObject>();

        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }

        managerObject = gameObject;

    }
}
