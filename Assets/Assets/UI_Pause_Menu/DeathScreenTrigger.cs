using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Lumin;
using UnityEngine.SceneManagement;
public class DeathScreenTrigger : MonoBehaviour
{
    /// <summary>
    /// confessing my love for you leo
    /// </summary>

    // Update is called once per frame
    [SerializeField] private KeyCode Button;
    [SerializeField] private Scene UslessVeriablelol; //haha get rid of this shit leo lol
    void Update()
    {
        if (Input.GetKeyDown(Button))
        {
            SceneManager.LoadScene("DeathScene");
        }
    }
}
