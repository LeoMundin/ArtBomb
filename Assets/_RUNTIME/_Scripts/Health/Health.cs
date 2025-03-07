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
        
    }

    /// <summary>
    /// Called when the current health is 0. Base function prints a string saying that the object has died.
    /// </summary>
    public virtual void OnDie() 
    { 
        Debug.Log(string.Format("{0} has died!", gameObject.name));
    }

}
