
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(SO_Item_Equip))]
public class SO_Item_Equip_Editor : SO_Item_Default_Editor
{
    private SerializedProperty _itemEquipEffect;
    private SerializedProperty _equipIncrease;



    protected override void OnEnable()
    {
        base.OnEnable();
        _itemEquipEffect = serializedObject.FindProperty("itemEquipEffect");
        _equipIncrease = serializedObject.FindProperty("equipIncrease");

        assetNamePrefix = "Item_Equip";
    }

   
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        
        EquipEditor();

        serializedObject.ApplyModifiedProperties();
    }

    private void EquipEditor()
    {

        // ===== EQUIP EFFECTS CONTENTS ===== //

        Rect headerRect = new Rect(leftMargin, lastRect.y += lastRect.height + 5, Screen.width - leftMargin * 2, headerStyle.fontSize);
        EditorGUI.LabelField(headerRect, "Equip Effects", headerStyle);

        lastRect = headerRect;

        Rect equipEffectRect = new Rect(lastRect.x, lastRect.y + lastRect.height + 10, lastRect.width, singleLine);
        EditorGUI.PropertyField(equipEffectRect, _itemEquipEffect);
        equipEffectRect.y += singleLine + 5;


        EItemEquipEffect equipEffectEnum = (EItemEquipEffect)_itemEquipEffect.intValue;


        switch (equipEffectEnum)
        {
            case EItemEquipEffect.None:
                break;
            case EItemEquipEffect.HealthUp:
                EditorGUI.PropertyField(equipEffectRect, _equipIncrease);
                break;
            case EItemEquipEffect.SpeedUp:
                EditorGUI.PropertyField(equipEffectRect, _equipIncrease);
                break;
            case EItemEquipEffect.DefenseUp:
                EditorGUI.PropertyField(equipEffectRect, _equipIncrease);
                break;
            case EItemEquipEffect.StrengthUp:
                EditorGUI.PropertyField(equipEffectRect, _equipIncrease);
                break;
            case EItemEquipEffect.MAX:
                break;
        }



        lastRect = equipEffectRect;
    }


}
