using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PaintingInteraction : InteractBase
{
    private GameObject plaqueUiPanel;
    private Text interactText;

    private void Awake()
    {
        interactText = GetComponentInChildren<Text>();
        //There has to be a better way to do this but I do not know it - O
        plaqueUiPanel = this.gameObject.transform.GetChild(0).transform.GetChild(0).gameObject;
        Debug.Log(plaqueUiPanel);
    }

    public override void OnInteract()
    {
        plaqueUiPanel.SetActive(true);
    }

}
