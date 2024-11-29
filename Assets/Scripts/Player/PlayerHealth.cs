using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : Health
{
    public override void OnDie()
    {
        base.OnDie();

        SceneManager.LoadScene("DeathScene");
    }
}
