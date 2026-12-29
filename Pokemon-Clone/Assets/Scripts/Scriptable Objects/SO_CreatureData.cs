using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

//declares how to unlock each move
[System.Serializable]
public class MoveUnlockClass
{
    public SO_Move_Base move;
    public int moveUnlockLevel;
    public SO_Item_Move moveUnlockItem;
}


[CreateAssetMenu(fileName = "Creature Data", menuName = "Scriptable Objects/Creature Data")]
public class SO_CreatureData : ScriptableObject
{
    //This is null if it is a parent creature. 
    //Parent Creature is the base version of that creature without any modifications, it's pure form.
    //If this creature derives from a creature, that creature is the parent.
    //Ex. Pikachu is a parentCreature and this Pikachu has modified values
    [SerializeField] public SO_CreatureData parentCreature = null;

    //[Header("General Creature Information")]
    [SerializeField] public string creatureName = "Creature";
    [TextArea] public string creatureDescription = "Creature Description";
    [SerializeField] public List<EElementalType> elementalType;
    //public Ability ability;
    [SerializeField] public Sprite frontSprite;
    [SerializeField] public Sprite backSprite;
    [SerializeField] public List<MoveUnlockClass> availableMoves = new List<MoveUnlockClass>();

    //[Header("Creature Stats")]
    [Range(0f,100f)]
    [SerializeField] public int baseHealth = 50;

    [Range(0f, 100f)]
    [SerializeField] public int baseStrength = 50;

    [Range(0f, 100f)]
    [SerializeField] public int baseSpeed = 50;

    [Range(0f, 100f)]
    [SerializeField] public int baseDefense = 50;

    //[Header("Current Creature Properties")]
    //If we want to add a multiplier to the creature stats. Manually buffing them
    [SerializeField] public float maxHealthMultiplier = 1;
    [SerializeField] public float maxStrengthMultiplier = 1;
    [SerializeField] public float maxSpeedMultiplier = 1;
    [SerializeField] public float maxDefenseMultiplier = 1;

    [Space]
    //Information Specific to individual versions of the creature
    [SerializeField] public int currentLevel = 1;
    [SerializeField] public int currentHealth;
    [SerializeField] public SO_Item_Equip currentItemEquipped = null;
    [SerializeField] public List<EStatusCondition> currentStatusConditions;
    [SerializeField] public List<MoveUnlockClass> currentMoves = new List<MoveUnlockClass>(4);

    [SerializeField] public int currentEquipIncrease_Health;
    [SerializeField] public int currentEquipIncrease_Strength;
    [SerializeField] public int currentEquipIncrease_Speed;
    [SerializeField] public int currentEquipIncrease_Defense;


    //======================= STATISTIC FUNCTIONS ==========================//

    //Get the statistics based on the current level
    public int GetMaxHealth()
    {
        return baseHealth * Mathf.Max((currentLevel / 3), 1) + currentEquipIncrease_Health;
    }
    public int GetMaxStrength()
    {
        return baseStrength * Mathf.Max((currentLevel / 3), 1) + currentEquipIncrease_Strength;
    }
    public int GetMaxSpeed()
    {
        return baseSpeed * Mathf.Max((currentLevel / 3), 1) + currentEquipIncrease_Speed;
    }
    public int GetMaxDefense()
    {
        return baseDefense * Mathf.Max((currentLevel / 3), 1) + currentEquipIncrease_Defense;
    }

    //======================= HELPER FUNCTIONS ==========================//

    //Call this to add equipment onto Creature
    public void OnEquip(SO_Item_Equip _itemToEquip)
    {
        currentItemEquipped = _itemToEquip;
        currentItemEquipped.OnUse(this);
    }

    //Call this to remove equipment on Creature
    public void OnRemoveEquipment()
    {
        currentItemEquipped.OnRemove(this);
        currentItemEquipped = null;
    }
    //Use these functions to update stats based on the equipment effect. Called in the SO_Item_Equip
    public void UpdateCurrentEquipHealth(int amount)
    {
        currentEquipIncrease_Health += amount;
    }
    public void UpdateCurrentEquipStrength(int amount)
    {
        currentEquipIncrease_Strength += amount;
    }
    public void UpdateCurrentEquipSpeed(int amount)
    {
        currentEquipIncrease_Speed += amount;
    }
    public void UpdateCurrentEquipDefense(int amount)
    {
        currentEquipIncrease_Defense += amount;
    }


    //Call this when using healing items to affect current health
    public void UpdateCurrentHealth(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, GetMaxHealth());
    }


    //returns if successful in removing condition or not
    public bool RemoveStatusCondition(EStatusCondition condition)
    {
        if (!currentStatusConditions.Contains(condition)) return false;

        currentStatusConditions.Remove(condition);
        return true;
    }

    //returns if successful in adding condition or not
    public bool AddStatusCondition(EStatusCondition condition)
    {
        if (currentStatusConditions.Contains(condition)) return false;

        currentStatusConditions.Add(condition);
        return true;
    }

    //Set the level of the Creature
    public void SetLevel(int level)
    {
        currentLevel = level;
    }
    public void SetLevel_Random(int minLevel, int maxLevel)
    {
        currentLevel = Random.Range(minLevel, maxLevel);
    }



    //======================= CREATION FUNCTIONS ==========================//

    public string GetFilePath()
    {
        return AssetDatabase.GetAssetPath(this);
    }

    [ContextMenu("Create Child Creature")]
    public SO_CreatureData CreateChildCreature()
    {
        if(this.parentCreature != null)
        {
            Debug.LogWarning("Trying to make a child of a child. Ensure it is a parentCreature");
            return null;
        }

        SO_CreatureData childCreature = CreateInstance<SO_CreatureData>();

        FillInfoBasedOnParentCreature(this, childCreature);
        childCreature.name = this.name + "_Child";
        childCreature.parentCreature = this;

        //If we're creating this creature in the editor and not through the game we should add it to the scriptable object parent
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            string assetPath = AssetDatabase.GetAssetPath(this);

            AssetDatabase.AddObjectToAsset(childCreature, assetPath);
            AssetDatabase.SetMainObject(this, assetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
        #endif


        return childCreature;
    }


    //Called when user presses button to update child info in editor
    public void UpdateChildrenInfo()
    {
        Object[] childObjects = AssetDatabase.LoadAllAssetsAtPath(GetFilePath());


        for (int i = 0; i < childObjects.Length; i++)
        {
            SO_CreatureData data = childObjects[i] as SO_CreatureData;

            if (data.parentCreature == null) continue; //if it's the parent creature then don't update it's information. Only for children

            data.FillInfoBasedOnParentCreature(this, data);
        }
    }
    private void FillInfoBasedOnParentCreature(SO_CreatureData _parentCreature, SO_CreatureData _childCreature)
    {
        _childCreature.parentCreature = _parentCreature;
        
        _childCreature.creatureName = _parentCreature.creatureName;
        _childCreature.creatureDescription = _parentCreature.creatureDescription;
        _childCreature.elementalType = _parentCreature.elementalType;
        _childCreature.frontSprite = _parentCreature.frontSprite;
        _childCreature.backSprite = _parentCreature.backSprite;

        _childCreature.baseHealth = _parentCreature.baseHealth;
        _childCreature.baseStrength = _parentCreature.baseStrength;
        _childCreature.baseSpeed = _parentCreature.baseSpeed;
        _childCreature.baseDefense = _parentCreature.baseDefense;

        _childCreature.availableMoves = _parentCreature.availableMoves;

    }

    [ContextMenu("Delete")]
    public void DeleteInstance()
    {
        AssetDatabase.RemoveObjectFromAsset(this);
        Object.DestroyImmediate(this, true);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    public void Awake()
    {
        //Set the current health to the max of the level on initializing the Scriptable Object
        currentHealth = GetMaxHealth();

        if (availableMoves == null)
        {
            Debug.Log("Updating Available Moves");
            availableMoves = new List<MoveUnlockClass>();
        }
        if(currentMoves.Count != 4)
        {
            currentMoves.Clear();
            for(int i = 0; i < 4; i++)
            {
                currentMoves.Add(null);
            }
        }
    }

}
