using UnityEngine;

[System.Serializable]
public class Health
{
    int maxHealth;
    int currentHealth;

    public int _maxHealth =>maxHealth;
    public int _currentHealth => currentHealth;

    public Health(int maxHealth){
        this.maxHealth = maxHealth;
        currentHealth = maxHealth;
    }


/// <summary>
/// I take dmg to not go lower than 0
/// 
/// </summary>
/// <param name="amount"></param>
    public void TakeDmg(int amount)
    {
        if (currentHealth <= 0) return;

        currentHealth-=amount;

        if(currentHealth <= 0)
        {
            currentHealth = 0;
            Debug.Log("Dead");
        }
    }

/// <summary>
/// Heal cant exceed MaxHealth 
/// </summary>
/// <param name="amount"></param>
    public void Heal(int amount)
    {
        if(currentHealth>=maxHealth) return;
        
        currentHealth+= amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
            Debug.Log("Overheal");
        }
    }
}
