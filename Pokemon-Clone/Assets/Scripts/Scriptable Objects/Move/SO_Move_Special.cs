using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Move_Special", menuName = "Scriptable Objects/Moves/Special")]
public class SO_Move_Special : SO_Move_Base
{
    [Tooltip("The amount of damage to deal scaled with the special attack stat")]
    [SerializeField] private int power; 
}
