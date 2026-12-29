using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Move_Special", menuName = "Scriptable Objects/Moves/Special")]
public class SO_Move_Special : SO_Move_Base
{
    [Tooltip("The amount of damage to deal scaled with the special attack stat")]
    [SerializeField] public int power;

    protected override void Awake()
    {
        base.Awake();
        moveType = EMoveType.Special;

        #if UNITY_EDITOR
        moveTypeTexture = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Sprites/Icons/Move Type/MoveType_Special.png");
        #endif
    }

}
