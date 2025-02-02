using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    public float currentHealth { get; private set; }
    [SerializeField] protected float maxHealth = 3f;
    private bool isDead = false;
    private MeshRenderer meshRender;

    public virtual void Awake()
    {
        currentHealth = maxHealth;
        meshRender = GetComponentInChildren<MeshRenderer>();
    }

    public virtual void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0 && !isDead)
        {
            isDead = true;
            OnDie();
        }
        StartCoroutine(Damageflash());
    }

    public virtual void OnDie() 
    { 
        Debug.Log(string.Format("{0} has died!", gameObject.name));
    }

    IEnumerator Damageflash()
    {
        Color col = meshRender.material.color;
        meshRender.material.SetColor("_BaseColor", Color.red);
        yield return new WaitForSeconds(0.8f);
        meshRender.material.SetColor("_BaseColor", col);
    }
}
