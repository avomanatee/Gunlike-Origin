using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthScript : MonoBehaviour
{
    public int damage;
    public int maxHealth;
    public int curHealth;
    // Start is called before the first frame update


    private void Start()
    {
        curHealth = maxHealth;
    }
    public void TakeDamage(int amount)
    {
        curHealth -= amount;
        if (curHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}
