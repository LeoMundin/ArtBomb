using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Lumin;
using UnityEngine.SceneManagement;
public class DeathScreenTrigger : MonoBehaviour
{
    [SerializeField] private KeyCode Button;
    void Update()
    {
        if (Input.GetKeyDown(Button))
        {
            SceneManager.LoadScene("DeathScene");
        }
    }
}
