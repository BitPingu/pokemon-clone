
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(SO_Item_Default))]
public class SO_Item_Default_Editor : Editor
{
    protected SerializedProperty _itemName;
    protected SerializedProperty _itemDescription;
    protected SerializedProperty _itemType;
    protected SerializedProperty _itemSprite;


    //GUI Styles
    protected GUIStyle headerStyle;
    protected GUIStyle normalStyle;
    protected GUIStyle textAreaStyle;
    protected GUIStyle buttonStyle;

    protected Rect lastRect;
    protected bool updatedName = false;
    protected string assetNamePrefix;

    protected float singleLine;
    protected readonly float leftMargin = 30;
    protected readonly float topMargin = 20;


    protected virtual void OnEnable()
    {
        _itemName = serializedObject.FindProperty("itemName");
        _itemDescription = serializedObject.FindProperty("itemDescription");
        _itemType = serializedObject.FindProperty("itemType");
        _itemSprite = serializedObject.FindProperty("itemSprite");

        singleLine = EditorGUIUtility.singleLineHeight;

        assetNamePrefix = "Item_Default";

    }

    protected virtual void GUIStyleInitialization()
    {
        //GUI Style Creation
        normalStyle = new GUIStyle();
        normalStyle.alignment = TextAnchor.UpperLeft;
        normalStyle.fontSize = 12;
        normalStyle.fontStyle = FontStyle.Normal;
        normalStyle.normal.textColor = Color.white;

        headerStyle = new GUIStyle();
        headerStyle.alignment = TextAnchor.UpperLeft;
        headerStyle.fontSize = 18;
        headerStyle.fontStyle = FontStyle.Bold;
        headerStyle.normal.textColor = Color.white;

        textAreaStyle = new GUIStyle(EditorStyles.textArea);
        textAreaStyle.wordWrap = true;
        textAreaStyle.alignment = TextAnchor.UpperLeft;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.normal.textColor = Color.yellow;
        buttonStyle.fontSize = 12;
        buttonStyle.alignment = TextAnchor.MiddleCenter;

    }
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        GUIStyleInitialization();
        GUILayout.Space(Screen.height);


        #region General Item Contents
        //Split the Information in 1/3 (---|-----)
        //This rect is one that splits inspector in a third. (Left = left screen, Right = right screen)
        //Will have to manually adjust Y and Height, this just gets the x positioning
        Rect thirdLeftRect = new Rect(leftMargin, 0, Screen.width / 3, singleLine);
        Rect thirdRightRect = new Rect(thirdLeftRect.width + leftMargin, 0, thirdLeftRect.width * 2 - leftMargin * 2, singleLine);

        // ===== ITEM NAME ===== //
        Rect headerRect = new Rect(thirdRightRect.x, topMargin, thirdRightRect.width, headerStyle.fontSize);
        lastRect = headerRect;

        string prevName = _itemName.stringValue;
        _itemName.stringValue = EditorGUI.TextArea(headerRect, _itemName.stringValue, headerStyle);
        if (prevName != _itemName.stringValue)
        {
            updatedName = true;
        }


        // ===== ITEM DESCRIPTION ===== //
        Rect itemDescriptionRect = new Rect(lastRect.x, lastRect.y + lastRect.height + 5, thirdRightRect.width, 80);
        lastRect = itemDescriptionRect;

        _itemDescription.stringValue = EditorGUI.TextArea(itemDescriptionRect, _itemDescription.stringValue, textAreaStyle);



        // ===== ITEM SPRITE TEXTURE ===== //
        float widthHeightOfTexture = itemDescriptionRect.y + itemDescriptionRect.height - topMargin;
        Rect itemSpriteTexture = new Rect(Mathf.Max(thirdLeftRect.width - widthHeightOfTexture, leftMargin),
                                            topMargin,
                                            widthHeightOfTexture,
                                            widthHeightOfTexture);
        lastRect = itemSpriteTexture;

        DrawTexture(itemSpriteTexture, _itemSprite);



        // ===== BUTTON FOR UPDATING NAME ===== //

        Rect buttonRect = new Rect(lastRect.x, itemDescriptionRect.y + itemDescriptionRect.height + 5, thirdRightRect.x + thirdRightRect.width - lastRect.x, singleLine);

        if (updatedName)
        {
            if (GUI.Button(buttonRect, "* Rename Asset", buttonStyle))
            {
                updatedName = false;
                RenameAsset((SO_Item_Base)target, $"{assetNamePrefix}_{_itemName.stringValue}");
            }
        }

        lastRect = buttonRect;

        #endregion General Item Contents



        serializedObject.ApplyModifiedProperties();
    }

    protected virtual void RenameAsset(Object obj, string newName)
    {
        AssetDatabase.RenameAsset(AssetDatabase.GetAssetPath(obj), newName);
    }

    protected virtual void DrawTexture(Rect rect, SerializedProperty property)
    {
         property.objectReferenceValue = EditorGUI.ObjectField(rect, property.objectReferenceValue, typeof(Sprite), false) as Sprite;
    }

    //Update preview with the front sprite image
    public override Texture2D RenderStaticPreview(string assetPath, Object[] subAssets, int width, int height)
    {
        SO_Item_Base item = (SO_Item_Base)target;

        if (item == null || item.itemSprite == null) return null;

        //The texture we create should be a supported format
        Texture2D tex = new Texture2D(width, height);

        //Copies the sprite data from Front Sprite and applies it to the texture
        if (AssetPreview.GetAssetPreview(item.itemSprite) == null) return null;
        EditorUtility.CopySerialized(AssetPreview.GetAssetPreview(item.itemSprite), tex);

        return tex;
    }
}
