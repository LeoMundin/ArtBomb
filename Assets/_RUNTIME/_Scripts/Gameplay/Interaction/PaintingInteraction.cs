using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;

public class PaintingInteraction : InteractBase
{
    private GameObject paintingCanvas;

    private void Awake()
    {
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

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && paintingCanvas.activeSelf)
        {
            StartCoroutine(waitRoutine());
        }
    }

    IEnumerator waitRoutine()
    {
        yield return new WaitForEndOfFrame();
        paintingCanvas.SetActive(false);
        isInteracted = false;
    }
}
