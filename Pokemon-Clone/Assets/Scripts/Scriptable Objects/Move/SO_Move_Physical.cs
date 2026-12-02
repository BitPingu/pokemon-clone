using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Move_Physical", menuName = "Scriptable Objects/Moves/Physical")]
public class SO_Move_Physical : SO_Move_Base
{
    [Tooltip("The amount of damage to deal scaled with the attack stat")]
    [SerializeField] private int power; 
}
