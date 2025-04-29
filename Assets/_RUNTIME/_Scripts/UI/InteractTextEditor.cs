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

    private void Awake()
    {
        pm = FindFirstObjectByType<PlayerStateManager>();
        intText = GetComponent<TextMeshPro>();

        
    }

    private void Start()
    {
        intText.text = ("Press " + pm.input.Player.Interact.GetBindingDisplayString() + " to interact");
    }
}
