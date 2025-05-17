using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class TutorialDoorText : MonoBehaviour
{
    TextMeshPro intText;
    PlayerStateManager pm;

    private void Awake()
    {
        pm = FindFirstObjectByType<PlayerStateManager>();
        intText = GetComponent<TextMeshPro>();

    }

    private void Start()
    {
        intText.text = ("Cause more chaos before escaping");
    }
}
