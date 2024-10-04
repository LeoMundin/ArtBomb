using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// see Rase Grapics for quotes and references 
/// </summary>
public class LowerGraphicsQuality : MonoBehaviour
{

    [SerializeField] Button button;

    void Start()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(LowerQuality);
        }
    }

    public void LowerQuality()
    {
        int currentQuality = QualitySettings.GetQualityLevel();
        if (currentQuality > 0)
        {
            QualitySettings.SetQualityLevel(currentQuality - 1);
            Debug.Log("Lowered");
        }
    }
}