using System;
using UnityEngine;



public class Health : MonoBehaviour
{
    [Tooltip("Health this object starts with. The only difference between a pirate (20), a boat (100) and the player (100) is this number.")]
    public float maxHealth = 100f;
    public float CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }
    public float Health01 => maxHealth > 0f ? CurrentHealth / maxHealth : 0f;
    public event Action<float, float> OnHealthChanged;
    public event Action OnDied;

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }


    public void TakeDamage(float amount)
    {
        if (IsDead) return;      
        if (amount <= 0f) return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (CurrentHealth <= 0f)
        {
            IsDead = true;
            OnDied?.Invoke();    
        }
    }


    // until ResetHealth - reviving is a decision, not a side effect.
    public void Heal(float amount)
    {
        if (IsDead) return;
        if (amount <= 0f) return;

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }



    public void ResetHealth()
    {
        CurrentHealth = maxHealth;
        IsDead = false;
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }


    [ContextMenu("Take 10 Damage (test)")]
    private void TestDamage()
    {
        TakeDamage(10f);
    }
}
