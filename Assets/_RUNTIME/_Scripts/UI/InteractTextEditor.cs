using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InteractTextEditor : MonoBehaviour
{
    [SerializeField] TextMeshPro intText;
    [SerializeField] PlayerStateManager pm;
    Camera mainCam;

    private void Awake()
    {
        pm = FindFirstObjectByType<PlayerStateManager>();
        intText = GetComponent<TextMeshPro>();
        mainCam = Camera.main.GetComponent<Camera>();
    }

    private void Start()
    {
        intText.text = ("Press " + pm.input.Player.Interact.GetBindingDisplayString() + " to interact");
    }

}
