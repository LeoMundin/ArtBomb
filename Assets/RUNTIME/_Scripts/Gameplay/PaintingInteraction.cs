using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PaintingInteraction : InteractBase
{
    private GameObject paintingCanvas;
    private Text interactText;

    private void Awake()
    {
        interactText = GetComponentInChildren<Text>();
        paintingCanvas = this.gameObject.transform.GetChild(0).gameObject;
        Debug.Log(paintingCanvas);
    }

    public override void OnInteract()
    {
        paintingCanvas.SetActive(true);
    }

}
