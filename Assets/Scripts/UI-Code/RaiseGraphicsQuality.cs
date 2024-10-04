using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RaiseGraphicsQuality : MonoBehaviour
{

    [SerializeField] Button button;

    void Start()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(RaiseQuality); //This gets the on click and enables the thing bellow it
        }
    }

    public void RaiseQuality()
    {
        int currentQuality = QualitySettings.GetQualityLevel();
        if (currentQuality < QualitySettings.names.Length - 1)
        {
            QualitySettings.SetQualityLevel(currentQuality + 1); //gets current graphics index and plus 1 simples
            Debug.Log("Rased (::::");
        }
    }
}