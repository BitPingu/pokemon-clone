using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Move_Status", menuName = "Scriptable Objects/Moves/Status")]
public class SO_Move_Status : SO_Move_Base
{
    // status conditions, stats affected, etc.

    protected override void Awake()
    {
        base.Awake();
        moveType = EMoveType.Status;

        #if UNITY_EDITOR
        moveTypeTexture = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Sprites/Icons/Move Type/MoveType_Status.png");
        #endif
    }
}
