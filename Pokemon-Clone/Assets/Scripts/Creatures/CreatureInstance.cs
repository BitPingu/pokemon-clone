using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

[System.Serializable]
public class CreatureInstance
{
    // creature data
    public SO_CreatureData CreatureData { get; set;}
    public string Name => CreatureData.creatureName;

    // base stats (from SO)
    // dynamically updates on every call using (=>)
    // we could apply any multipliers here
    public int MaxHealth => CreatureData.baseHealth;
    public int Strength => CreatureData.baseStrength;
    public int Speed => CreatureData.baseSpeed;
    public int Defense => CreatureData.baseDefense;

    // individual stats (for instance)
    public int CurrentLevel { get; set; }
    public int CurrentHealth { get; set; }

    public CreatureInstance(SO_CreatureData creatureData)
    {
        this.CreatureData = creatureData;
        
        if(creatureData == null)
        {
            Debug.LogWarning($"WARNING: Creature: {this.Name} doesn't have an SO_CreatureData attached. Please set one");
            return;
        }

        // set starting health
        this.CurrentHealth = MaxHealth;
    }

    public virtual void Damage(int damageAmount)
    {
        // prevent negative
        int damageTaken = Mathf.Min(damageAmount, CurrentHealth);

        UpdateUI($"{Name} took {damageTaken} damage");


        // take damage
        CurrentHealth -= damageTaken;

        if (CurrentHealth <= 0)
        {
            UpdateUI($"{Name} fainted!");
            // state automatically ends
        }
    }

    private void UpdateUI(string newText, float timeOnScreen = 1.5f)
    {
        GameManager.Instance.EventSender.OnUpdateBattleTextEventSend(newText, timeOnScreen);
    }
}
