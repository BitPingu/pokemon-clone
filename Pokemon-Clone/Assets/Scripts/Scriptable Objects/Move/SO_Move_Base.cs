using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class SO_Move_Base : ScriptableObject
{
    [SerializeField] public string moveName;
    [TextArea][SerializeField] public string moveDescription;
    [SerializeField] public EMoveType moveType;
    [SerializeField] public EElementalType moveElementType;

    [Tooltip("The amount times this move can be used")]
    [SerializeField] public int pp;

    //This will automatically be set in the custom inspector. No need to manually assign it
    [SerializeField] public Texture2D moveTypeTexture;

    protected virtual void Awake()
    {
       //Called when the Scriptable Object is created in the editor
    }

    //Pass a creature through this method to use on specific creature. 
    public virtual void OnUse(SO_CreatureData _creatureData)
    {
        
    }
}
