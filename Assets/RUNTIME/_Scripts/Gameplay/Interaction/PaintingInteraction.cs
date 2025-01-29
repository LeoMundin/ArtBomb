using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PaintingInteraction : InteractBase
{
    private GameObject paintingCanvas;
    private Text interactText;
    private bool isInteracted;

    private void Awake()
    {
        interactText = GetComponentInChildren<Text>();
        paintingCanvas = this.gameObject.transform.GetChild(0).gameObject;
        isInteracted = false;
    }

    public override void OnInteract()
    {
        if (isInteracted)
        {
            StartCoroutine(waitRoutine());
        }
        else
        {
            paintingCanvas.SetActive(true);
            isInteracted = true;
        }
    }

    IEnumerator waitRoutine()
    {
        yield return new WaitForEndOfFrame();
        paintingCanvas.SetActive(false);
        isInteracted = false;
    }
}
