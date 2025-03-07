using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIHealthManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _uiText;
    [SerializeField] private GameObject playerHealth;

    private void Awake()
    {
        _uiText = GetComponentInChildren<TextMeshProUGUI>();
    }

    private void LateUpdate()
    {
        if (_uiText != null && playerHealth != null)
        {
            _uiText.text = playerHealth.GetComponent<PlayerHealth>().currentHealth.ToString();
        }
    }
}
