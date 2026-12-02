using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class SO_Move_Base : ScriptableObject
{
    public string moveName;
    [TextArea] public string moveDescription;
    public EMoveType moveType;

    [Tooltip("The amount times this move can be used")]
    [SerializeField] private int pp; 

    protected virtual void Awake()
    {
       //Called when the Scriptable Object is created in the editor
    }

    //Pass a creature through this method to use on specific creature. 
    public virtual void OnUse(SO_CreatureData _creatureData)
    {
        
    }
}
