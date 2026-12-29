
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(SO_Item_Consumable))]
public class SO_Item_Consumable_Editor : SO_Item_Default_Editor
{
    private SerializedProperty _consumeEffect;
    private SerializedProperty _healHPAmount;


    protected override void OnEnable()
    {
        base.OnEnable();
        _consumeEffect = serializedObject.FindProperty("consumeEffect");
        _healHPAmount = serializedObject.FindProperty("healHPAmount");

        assetNamePrefix = "Item_Consumable";

    }

    
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
      
        ConsumableEditor();

        serializedObject.ApplyModifiedProperties();
    }

    private void ConsumableEditor()
    {

        // ===== CONSUMABLE EFFECTS CONTENTS ===== //

        Rect consumeEffectsRect = new Rect(leftMargin, lastRect.y += lastRect.height + 5, Screen.width - leftMargin * 2, headerStyle.fontSize);
        EditorGUI.LabelField(consumeEffectsRect, "Consumable Effects", headerStyle);

        lastRect = consumeEffectsRect;

        Rect consumeEffectRect = new Rect(lastRect.x, lastRect.y + lastRect.height + 10, lastRect.width, singleLine);
        EditorGUI.PropertyField(consumeEffectRect, _consumeEffect);
        consumeEffectRect.y += singleLine + 5;


        EItemConsumableEffect consumeEffectInt = (EItemConsumableEffect)_consumeEffect.intValue;


        switch (consumeEffectInt)
        {
            case EItemConsumableEffect.None:
                break;

            case EItemConsumableEffect.Heal_HP:
                EditorGUI.PropertyField(consumeEffectRect, _healHPAmount);
                break;

            case EItemConsumableEffect.Heal_Burn:
                break;

            case EItemConsumableEffect.Heal_Poison:
                break;

            case EItemConsumableEffect.MAX:
                break;
        }



        lastRect = consumeEffectRect;
    }


}
