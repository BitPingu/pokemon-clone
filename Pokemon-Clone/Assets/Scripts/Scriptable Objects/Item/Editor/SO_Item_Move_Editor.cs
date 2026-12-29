using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(SO_Item_Move))]
public class SO_Item_Move_Editor : SO_Item_Default_Editor
{
    private SerializedProperty _move;
    private SerializedProperty _creaturesAbleToLearnMove;


    protected override void OnEnable()
    {
        base.OnEnable();
        _move = serializedObject.FindProperty("move");
        _creaturesAbleToLearnMove = serializedObject.FindProperty("creaturesAbleToLearnMove");

        assetNamePrefix = "Item_Move";
    }


    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        MoveEditor();

        serializedObject.ApplyModifiedProperties();
    }

    private void MoveEditor()
    {
        if(_move.objectReferenceValue != null)
        {
            SO_Move_Base move = _move.objectReferenceValue as SO_Move_Base;
            _itemName.stringValue = move.moveName + " Disc";

            _itemDescription.stringValue = move.moveDescription;

        }
        
        // ===== MOVE EFFECTS CONTENTS ===== //

        Rect headerRect = new Rect(leftMargin, lastRect.y += lastRect.height + 5, Screen.width - leftMargin * 2, headerStyle.fontSize);
        EditorGUI.LabelField(headerRect, "Move Effects", headerStyle);

        lastRect = headerRect;

        Rect propertyRect = new Rect(lastRect.x, lastRect.y + lastRect.height, lastRect.width, singleLine);

        //Display Move
        Object obj = _move.objectReferenceValue;
        EditorGUI.PropertyField(propertyRect, _move);
        if(_move.objectReferenceValue != obj)
        {
            updatedName = true;
        }


        propertyRect.y += propertyRect.height + 5;

        EditorGUI.PropertyField(propertyRect, _creaturesAbleToLearnMove);
    }
}
