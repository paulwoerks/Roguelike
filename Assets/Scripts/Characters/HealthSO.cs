using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerHealth", menuName = "Characters/Health/Health")]
public class HealthSO : SO
{
    [SerializeField] int maxHealth;
    [SerializeField] int currentHealth;

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;

    public void SetMaxHealth(int maxHealth)
    {
        this.maxHealth = maxHealth;
    }

    public void SetCurrentHealth(int currentHealth)
    {
        this.currentHealth = currentHealth;
    }

    public void Damage(int damage)
    {
        currentHealth -= damage;
    }

    public void Heal(int health)
    {
        currentHealth += health;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
    }
}
