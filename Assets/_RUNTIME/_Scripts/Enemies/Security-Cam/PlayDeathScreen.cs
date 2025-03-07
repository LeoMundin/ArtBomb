using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayDeathScreen : MonoBehaviour 
{   
    public void OnDeathScreen()
    {
        StartCoroutine(DeathDelay());
    }

    IEnumerator DeathDelay()
    {
        yield return new WaitForSeconds(0.7f);
        SceneManager.LoadScene("DeathScene");
        StopAllCoroutines();
    }

}
