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

    private void Update()
    {
        Vector3 direction = mainCam.GetComponentInChildren<Transform>().position - transform.position;
        Quaternion rotation = Quaternion.LookRotation(direction);
        rotation.Set(rotation.x, rotation.y + 180, rotation.z, rotation.w);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * 10);
    }
}
