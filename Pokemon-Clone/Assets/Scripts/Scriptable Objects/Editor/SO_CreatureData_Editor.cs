
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using static SO_CreatureData_Editor;
using static UnityEditor.PlayerSettings.SplashScreen;



[CustomEditor(typeof(SO_CreatureData))]
[CanEditMultipleObjects]
public class SO_CreatureData_Editor : Editor
{
    private SerializedProperty _parentCreature;
    private SerializedProperty _creatureName;
    private SerializedProperty _creatureDescription;
    private SerializedProperty _elementalType;

    private SerializedProperty _frontSprite;
    private SerializedProperty _backSprite;

    private SerializedProperty _availableMoves;

    private SerializedProperty _baseHealth;
    private SerializedProperty _baseStrength;
    private SerializedProperty _baseSpeed;
    private SerializedProperty _baseDefense;
                             
    //If we want to add a mul_tiplier to the creature stats. Manually buffing them
    private SerializedProperty _maxHealthMultiplier;
    private SerializedProperty _maxStrengthMultiplier;
    private SerializedProperty _maxSpeedMultiplier;
    private SerializedProperty _maxDefenseMultiplier;

    private SerializedProperty _move;
    private SerializedProperty _moveUnlockLevel;
    private SerializedProperty _moveUnlockItem;

    //Information Specific to_ individual versions of the creature
    private SerializedProperty _currentLevel;
    private SerializedProperty _currentHealth;
    private SerializedProperty _currentItemEquipped;
    private SerializedProperty _currentStatusConditions;
                             
    private SerializedProperty _currentEquipIncrease_Health;
    private SerializedProperty _currentEquipIncrease_Strength;
    private SerializedProperty _currentEquipIncrease_Speed;
    private SerializedProperty _currentEquipIncrease_Defense;

    private SerializedProperty _currentMoves;

    private SO_CreatureData _creatureDataTarget;


    private Rect lastRect;

    private float singleLine;
    private readonly float leftMargin = 30;
    private readonly float topMargin = 20;
    private readonly float headerSpace = 30;

    private bool isParentObject = false;
    private bool isInEditMode = true;

    //Get a list of all the element Icons to use in the Editor Window
    private Texture[] elementIconPaths = new Texture[(int)EElementalType.MAX];
    private Texture[] statusIconPaths = new Texture[(int)EStatusCondition.MAX];

    //Dropdowns
    private bool elementDropdown = false;
    private bool statusDropdown = false;
    private bool currentMoveDropdown = false;

    //Drag Controls
    private float dragStartX;
    private int dragStartValue;

    //Scroll View Controls
    private Vector2 scrollPos;

    //Colours 
    Color buttonNormalColor = new Color32(88, 88, 88, 255);
    Color darkGray = new Color(0.164f, 0.164f, 0.164f, 1f);
    Gradient statsGradient = new Gradient();

    //Editor GUIStyles
    private GUIStyle creatureNameStyle;
    private GUIStyle headerStyle;
    private GUIStyle normalStyle;
    private GUIStyle grayedOutStyle;
    private GUIStyle normalCenteredStyle;
    private GUIStyle normalRightStyle;
    private GUIStyle buttonStyle;
    private GUIStyle textAreaStyle;
    private GUIStyle textAreaNoEditStyle;
    private GUIStyle editButtonStyle;


    //Reorderable Lists
    private ReorderableList availableMovesList;
    private ReorderableList currentMovesList;
    private int selectedElement_AvailableMoves;
    private int selectedElement_CurrentMoves;
    public struct MovesInfoStruct
    {
        public int moveSlotIndex;
        public Rect moveRect;

        public MovesInfoStruct(int _moveSlotIndex, Rect _moveRect)
        {
            moveSlotIndex = _moveSlotIndex;
            moveRect = _moveRect;
        }
    };

    private MovesInfoStruct movesInfoStruct;

    private void OnEnable()
    {
        _parentCreature = serializedObject.FindProperty("parentCreature");
        _creatureName = serializedObject.FindProperty("creatureName");
        _creatureDescription = serializedObject.FindProperty("creatureDescription");
        _elementalType = serializedObject.FindProperty("elementalType");

        _frontSprite = serializedObject.FindProperty("frontSprite");
        _backSprite = serializedObject.FindProperty("backSprite");

        _availableMoves = serializedObject.FindProperty("availableMoves");

        _baseHealth = serializedObject.FindProperty("baseHealth");
        _baseStrength = serializedObject.FindProperty("baseStrength");
        _baseSpeed = serializedObject.FindProperty("baseSpeed");
        _baseDefense = serializedObject.FindProperty("baseDefense");

        _maxHealthMultiplier = serializedObject.FindProperty("maxHealthMultiplier");
        _maxStrengthMultiplier = serializedObject.FindProperty("maxStrengthMultiplier");
        _maxSpeedMultiplier = serializedObject.FindProperty("maxSpeedMultiplier");
        _maxDefenseMultiplier = serializedObject.FindProperty("maxDefenseMultiplier");

        _currentLevel = serializedObject.FindProperty("currentLevel");
        _currentHealth = serializedObject.FindProperty("currentHealth");
        _currentItemEquipped = serializedObject.FindProperty("currentItemEquipped");
        _currentStatusConditions = serializedObject.FindProperty("currentStatusConditions");

        _currentEquipIncrease_Health = serializedObject.FindProperty("currentEquipIncrease_Health");
        _currentEquipIncrease_Strength = serializedObject.FindProperty("currentEquipIncrease_Strength");
        _currentEquipIncrease_Speed = serializedObject.FindProperty("currentEquipIncrease_Speed");
        _currentEquipIncrease_Defense = serializedObject.FindProperty("currentEquipIncrease_Defense");

        _currentMoves = serializedObject.FindProperty("currentMoves");

        singleLine = EditorGUIUtility.singleLineHeight;
        _creatureDataTarget = (SO_CreatureData)target;
        isParentObject = _parentCreature.objectReferenceValue == null;
        isInEditMode = isParentObject;
        GetElementIconAssetPaths();
        InitializeGradient();

        SetupAvailableMovesList();
        SetupCurrentMovesList();
    }

    #region Available Moves List Setup
    private void SetupAvailableMovesList()
    {
        availableMovesList = new ReorderableList(serializedObject, _availableMoves, true, true, true, true);

     
        availableMovesList.drawElementCallback = (Rect rect, int i, bool isActive, bool isFocused) =>
        {
            //Set the selected foldout
            if(availableMovesList.IsSelected(i))
            {
                selectedElement_AvailableMoves = i;
            }

            _move = _availableMoves.GetArrayElementAtIndex(i).FindPropertyRelative("move");
            _moveUnlockLevel = _availableMoves.GetArrayElementAtIndex(i).FindPropertyRelative("moveUnlockLevel");
            _moveUnlockItem = _availableMoves.GetArrayElementAtIndex(i).FindPropertyRelative("moveUnlockItem");

            //Display the Move Property
            Rect moveNumberLabelRect = new Rect(rect.x, rect.y, 25, rect.height);
            Rect moveLabelRect = new Rect(moveNumberLabelRect.x + moveNumberLabelRect.width + 5, rect.y, 100, rect.height);
            Rect moveFieldRect = new Rect(moveLabelRect.x + moveLabelRect.width, rect.y, 100, rect.height);
            SO_Move_Base baseMove = _move.objectReferenceValue as SO_Move_Base;
            EditorGUI.LabelField(moveNumberLabelRect, $"{i.ToString()}. ");
            string moveName = baseMove == null ? "None" : baseMove.moveName;
            EditorGUI.LabelField(moveLabelRect, moveName);
            EditorGUI.PropertyField(moveFieldRect, _move, GUIContent.none);

            //Display the Level Property
            Rect moveLevelLabelRect = new Rect(moveFieldRect.x + moveFieldRect.width + 20, rect.y, 20, rect.height);
            DrawInt(moveLevelLabelRect, _moveUnlockLevel, 100, "lvl. ", 20);

        };

        availableMovesList.elementHeightCallback = (i) =>
        {
            return singleLine;
        };

        availableMovesList.drawHeaderCallback = (Rect rect) =>
        {
            EditorGUI.LabelField(rect, "Available Moves for Creature");
        };

        availableMovesList.onAddCallback = (availableMovesList) =>
        {
            AvailableMovesList_Add();
        };

        availableMovesList.onRemoveCallback = (availableMovesList) =>
        {
            AvailableMovesList_Remove();
        };
        availableMovesList.onCanRemoveCallback = (availableMovesList) =>
        {
            return true;
        };
    }

    private void AvailableMovesList_Add()
    {

        if (_availableMoves.arraySize == 0)
        {
            _availableMoves.arraySize++;
            serializedObject.ApplyModifiedProperties();

            return;
        }

        SerializedProperty selectedProperty;
        if (selectedElement_AvailableMoves < 0 || selectedElement_AvailableMoves > _availableMoves.arraySize)
        {
            selectedProperty = null;
        }
        else
        {
            selectedProperty = _availableMoves.GetArrayElementAtIndex(selectedElement_AvailableMoves);
        }

        int addPlacement = Mathf.Min(selectedElement_AvailableMoves + 1, _availableMoves.arraySize);
        if (selectedProperty == null) addPlacement = _availableMoves.arraySize - 1;
        _availableMoves.InsertArrayElementAtIndex(addPlacement);

        if (selectedProperty == null) return;

        //Set the information of the newly created element based on the currently selected element
        SerializedProperty property = _availableMoves.GetArrayElementAtIndex(addPlacement);
        property.FindPropertyRelative("move").objectReferenceValue = selectedProperty.FindPropertyRelative("move").objectReferenceValue;
        property.FindPropertyRelative("moveUnlockLevel").intValue = selectedProperty.FindPropertyRelative("moveUnlockLevel").intValue;
        property.FindPropertyRelative("moveUnlockItem").objectReferenceValue = selectedProperty.FindPropertyRelative("moveUnlockItem").objectReferenceValue;

        availableMovesList.Select(selectedElement_AvailableMoves + 1);

        EditorUtility.SetDirty(_creatureDataTarget);
        serializedObject.ApplyModifiedProperties();
    }

    private void AvailableMovesList_Remove()
    {
        if (_availableMoves.arraySize <= 0) return;
        if (selectedElement_AvailableMoves < 0)
        {
            _availableMoves.arraySize--;
        }
        else
        {
            _availableMoves.DeleteArrayElementAtIndex(selectedElement_AvailableMoves);
            selectedElement_AvailableMoves = -1;
        }

        EditorUtility.SetDirty(_creatureDataTarget);
        serializedObject.ApplyModifiedProperties();

    }
    #endregion Available Moves List Setup


    #region Available Moves List Setup
    private void SetupCurrentMovesList()
    {
        _currentMoves.arraySize = 4;
        serializedObject.ApplyModifiedProperties();
        currentMovesList = new ReorderableList(serializedObject, _currentMoves, true, true, false, false);
        

        currentMovesList.drawElementCallback = (Rect rect, int i, bool isActive, bool isFocused) =>
        {
            //Set the selected foldout
            if (currentMovesList.IsSelected(i))
            {
                selectedElement_CurrentMoves = i;
            }
            SerializedProperty move = _currentMoves.GetArrayElementAtIndex(i);

            //Display the Move Property
            Rect moveNumberLabelRect = new Rect(rect.x, rect.y, 10, rect.height);
            Rect moveLabelRect = new Rect(moveNumberLabelRect.x + moveNumberLabelRect.width + 5, rect.y, 100, rect.height);
            Rect moveFieldRect = new Rect(moveLabelRect.x + moveLabelRect.width, rect.y, 100, rect.height);
            SO_Move_Base baseMove = move.objectReferenceValue as SO_Move_Base;
            EditorGUI.LabelField(moveNumberLabelRect, $"{i.ToString()}. ");
            string moveName = baseMove == null ? "None" : baseMove.moveName;
            EditorGUI.LabelField(moveLabelRect, moveName);

            EditorGUI.PropertyField(moveFieldRect, move, GUIContent.none);


        };

        currentMovesList.elementHeightCallback = (i) =>
        {
            return singleLine;
        };

        currentMovesList.drawHeaderCallback = (Rect rect) =>
        {
            EditorGUI.LabelField(rect, "Current Moves for Creature");
        };

        currentMovesList.onAddCallback = (currentMovesList) =>
        {
            CurrentMovesList_Add();
        };

        currentMovesList.onRemoveCallback = (currentMovesList) =>
        {
            CurrentMovesList_Remove();
        };
        currentMovesList.onCanRemoveCallback = (currentMovesList) =>
        {
            return false;
        };
        currentMovesList.onCanAddCallback = (currentMovesList) =>
        {
            return false;
        };
    }

    private void CurrentMovesList_Add()
    {

       
    }

    private void CurrentMovesList_Remove()
    {
       

    }
    #endregion Available Moves List Setup

    private void InitializeGradient()
    {
        statsGradient = new Gradient();

        // Blend color from red at 0% to blue at 100%
        var colors = new GradientColorKey[7];
        colors[0] = new GradientColorKey(Color.red, 0.0f);
        colors[1] = new GradientColorKey(Color.red, 0.20f);
        colors[2] = new GradientColorKey(Color.yellow, 0.40f);
        colors[3] = new GradientColorKey(Color.yellow, 0.60f);
        colors[4] = new GradientColorKey(Color.green, 0.750f);
        colors[5] = new GradientColorKey(Color.green, 0.90f);
        colors[6] = new GradientColorKey(Color.cyan, 1.0f);

        // Blend alpha from opaque at 0% to transparent at 100%
        var alphas = new GradientAlphaKey[1];
        alphas[0] = new GradientAlphaKey(1.0f, 0.0f);

        statsGradient.SetKeys(colors, alphas);

    }

    private void GUIStyleInitialization()
    {
        //GUI Style Creation
        creatureNameStyle = new GUIStyle();
        creatureNameStyle.alignment = TextAnchor.MiddleLeft;
        creatureNameStyle.fontSize = 24;
        creatureNameStyle.fontStyle = FontStyle.Bold;
        creatureNameStyle.normal.textColor = Color.white;

        normalStyle = new GUIStyle();
        normalStyle.alignment = TextAnchor.UpperLeft;
        normalStyle.fontSize = 12;
        normalStyle.fontStyle = FontStyle.Normal;
        normalStyle.normal.textColor = Color.white;

        normalCenteredStyle = new GUIStyle();
        normalCenteredStyle.alignment = TextAnchor.MiddleCenter;
        normalCenteredStyle.fontSize = 12;
        normalCenteredStyle.fontStyle = FontStyle.Normal;
        normalCenteredStyle.normal.textColor = Color.white;

        normalRightStyle = new GUIStyle();
        normalRightStyle.alignment = TextAnchor.MiddleRight;
        normalRightStyle.fontSize = 12;
        normalRightStyle.fontStyle = FontStyle.Normal;
        normalRightStyle.normal.textColor = Color.white;

        grayedOutStyle = new GUIStyle();
        grayedOutStyle.alignment = TextAnchor.MiddleLeft;
        grayedOutStyle.fontSize = 11;
        grayedOutStyle.fontStyle = FontStyle.Normal;
        grayedOutStyle.normal.textColor = Color.gray;

        headerStyle = new GUIStyle();
        headerStyle.alignment = TextAnchor.UpperLeft;
        headerStyle.fontSize = 18;
        headerStyle.fontStyle = FontStyle.Bold;
        headerStyle.normal.textColor = Color.white;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.border = new RectOffset(0, 0, 0, 0);

        textAreaStyle = new GUIStyle(EditorStyles.textArea);
        textAreaStyle.wordWrap = true;
        textAreaStyle.alignment = TextAnchor.UpperLeft; 

        textAreaNoEditStyle = new GUIStyle(EditorStyles.label);
        textAreaNoEditStyle.normal.textColor = Color.white;
        textAreaNoEditStyle.wordWrap = true;
        textAreaNoEditStyle.alignment = TextAnchor.UpperLeft;

        editButtonStyle = new GUIStyle(EditorStyles.label);
        editButtonStyle.normal.textColor = Color.white;
        editButtonStyle.alignment = TextAnchor.MiddleRight;

    }

    private void GetElementIconAssetPaths()
    {
        elementIconPaths = new Texture[(int)EElementalType.MAX];

        for (int i = 0; i < (int)EElementalType.MAX; i++)
        {
            elementIconPaths[i] = AssetDatabase.LoadAssetAtPath<Texture>($"Assets/Art/Sprites/Element Icons/ElementIcon_{(EElementalType)i}.png");
        }

        statusIconPaths = new Texture[(int)EStatusCondition.MAX];

        for (int i = 0; i < (int)EStatusCondition.MAX; i++)
        {
            statusIconPaths[i] = AssetDatabase.LoadAssetAtPath<Texture>($"Assets/Art/Sprites/Status Icons/StatusIcon_{(EStatusCondition)i}.png");
        }
    }

    public override void OnInspectorGUI()
    {
        //base.OnInspectorGUI();


        GUIStyleInitialization();
        Event e = Event.current;

        serializedObject.Update();
        GUILayout.Space(Screen.height);

        // ===== EDIT MODE CONTENT ===== //
        if(isParentObject)
        {
            Rect toggleEditRect = new Rect(Screen.width - leftMargin * 1.5f, 5, 10, singleLine);
            isInEditMode = EditorGUI.Toggle(toggleEditRect, isInEditMode);
            EditorGUI.LabelField(new Rect(toggleEditRect.x - 60, toggleEditRect.y, 60, singleLine), "Edit Mode");
        }
        
        lastRect = new Rect(leftMargin, 0, Screen.width - leftMargin * 2, singleLine);



        //Split the Information in 1/3 (---|-----)
        //This rect is one that splits inspector in a third. (Left = left screen, Right = right screen)
        //Will have to manually adjust Y and Height, this just gets the x positioning
        Rect thirdLeftRect = new Rect(leftMargin, 0, Screen.width / 3, singleLine);
        Rect thirdRightRect = new Rect(thirdLeftRect.width + leftMargin, 0, thirdLeftRect.width * 2 - leftMargin * 2, singleLine);
        Rect halfLeftRect = new Rect(leftMargin, 0, Screen.width / 2, singleLine);
        Rect halfRightRect = new Rect(thirdLeftRect.width + leftMargin, 0, Screen.width - leftMargin * 2, singleLine);
        Rect headerRect = new Rect(leftMargin, lastRect.y + lastRect.height + headerSpace, Screen.width - leftMargin * 2, headerStyle.fontSize);
        Rect statusRect = new Rect();
        #region Creature Top Information



        // ===== CREATURE NAME ===== //
        Rect creatureNameRect = new Rect(thirdRightRect.x, topMargin, thirdRightRect.width, creatureNameStyle.fontSize);
        lastRect = creatureNameRect;
        
        if(isInEditMode)
        {
            _creatureName.stringValue = EditorGUI.TextArea(creatureNameRect, _creatureName.stringValue, creatureNameStyle);
        }
        else
        {
            EditorGUI.LabelField(creatureNameRect, _creatureName.stringValue, creatureNameStyle);
        }
            




        // ===== CREATURE ELEMENTS ===== //
        //Display elements
        Rect elementsRect = new Rect(lastRect.x, lastRect.y + lastRect.height + 5, 70, 25);
        lastRect = elementsRect;
        for(int i = 0 ; i < _elementalType.arraySize ; i++)
        {
            Rect newRect = new Rect(lastRect.x + (lastRect.width * i), lastRect.y, lastRect.width, lastRect.height);

            GUI.DrawTexture(newRect, elementIconPaths[_elementalType.GetArrayElementAtIndex(i).enumValueIndex]);
        }
       
        //DRAW THE + and - Buttons for adding or removing an element Typing
        if(isInEditMode && isParentObject)
        {
            Rect elementAddRect = new Rect(lastRect.x + lastRect.width * _elementalType.arraySize, lastRect.y, lastRect.height, lastRect.height);
            Rect elementRemoveRect = new Rect(elementAddRect.x + elementAddRect.width, lastRect.y, lastRect.height, lastRect.height);
            if (GUI.Button(elementAddRect, "+"))
            {
                elementDropdown = true;
            }
            if (GUI.Button(elementRemoveRect, "-"))
            {
                if(_elementalType.arraySize > 0)
                    _elementalType.arraySize -= 1;
            }
        }
       
       
      

        // ===== CREATURE DESCRIPTION ===== //
        Rect creatureDescriptionRect = new Rect(lastRect.x, lastRect.y + lastRect.height + 5, thirdRightRect.width, 80);
        lastRect = creatureDescriptionRect;

        if (elementDropdown || !isInEditMode)
        {
            EditorGUI.LabelField(creatureDescriptionRect, _creatureDescription.stringValue, textAreaNoEditStyle);
        }
        else
        {
            _creatureDescription.stringValue = EditorGUI.TextArea(creatureDescriptionRect, _creatureDescription.stringValue, textAreaStyle);
        }





        // ===== CREATURE SPRITE TEXTURE ===== //
        float widthHeightOfTexture = creatureDescriptionRect.y + creatureDescriptionRect.height - topMargin;
        Rect creatureSpriteTexture = new Rect(Mathf.Max(thirdLeftRect.width - widthHeightOfTexture, leftMargin),
                                            topMargin, 
                                            widthHeightOfTexture, 
                                            widthHeightOfTexture);
        lastRect = creatureSpriteTexture;

        DrawTexture(creatureSpriteTexture, _frontSprite, elementDropdown);



        #endregion Creature Top Information


        #region Base Stats Information

        headerRect = new Rect(leftMargin, lastRect.y + lastRect.height + headerSpace, Screen.width - leftMargin * 2, headerStyle.fontSize);
        lastRect = headerRect;
        EditorGUI.LabelField(headerRect, "Base Stats", headerStyle);

        //Draw the "Mult" text for the multipliers
        if(!isParentObject)
        {
            EditorGUI.LabelField(new Rect(Screen.width - leftMargin, headerRect.y, 0, singleLine), "Multiplier", normalRightStyle);

        }

        int maxBaseStat = 100;
       

        //Draw HP Slider
        DrawStatBar(_baseHealth, _maxHealthMultiplier, "Base Health", maxBaseStat);

        //Draw Strength Slider
        DrawStatBar(_baseStrength, _maxStrengthMultiplier, "Base Strength", maxBaseStat);

        //Draw Defense Slider
        DrawStatBar(_baseDefense, _maxDefenseMultiplier, "Base Defense", maxBaseStat);

        //Draw Speed Slider
        DrawStatBar(_baseSpeed, _maxSpeedMultiplier, "Base Speed", maxBaseStat);

        #endregion Base Stats Information



        #region Creature Sprite Information


        headerRect = new Rect(leftMargin, lastRect.y + lastRect.height + headerSpace, Screen.width - leftMargin * 2, headerStyle.fontSize);
        lastRect = headerRect;
        EditorGUI.LabelField(headerRect, "Creature Sprites", headerStyle);

        float spriteSize = 100;
        Rect frontSpriteRect = new Rect(leftMargin, lastRect.y + lastRect.height + 5, spriteSize, spriteSize);
        lastRect = frontSpriteRect;
        Rect backSpriteRect = new Rect(lastRect.x + lastRect.width + leftMargin, lastRect.y, spriteSize, spriteSize);

        Rect frontSpriteTextRect = new Rect(frontSpriteRect.x, frontSpriteRect.y + spriteSize + 5, spriteSize, singleLine);
        Rect backSpriteTextRect = new Rect(backSpriteRect.x, backSpriteRect.y + spriteSize + 5, spriteSize, singleLine);
        lastRect = frontSpriteTextRect;

        EditorGUI.LabelField(frontSpriteTextRect, "Front Sprite", normalCenteredStyle);
        EditorGUI.LabelField(backSpriteTextRect, "Back Sprite", normalCenteredStyle);

        DrawTexture(frontSpriteRect, _frontSprite, false);
        DrawTexture(backSpriteRect, _backSprite, false);

        #endregion Creature Sprite Information


        #region Creature Available Moves List
        if(isParentObject)
        {
            headerRect = new Rect(leftMargin, lastRect.y + lastRect.height + headerSpace, Screen.width - leftMargin * 2, headerStyle.fontSize);
            lastRect = headerRect;
            EditorGUI.LabelField(headerRect, "Available Moves", headerStyle);

            // ===== CREATURE AVAILABLE MOVES LIST ===== //
            Rect availableMovesListRect = new Rect(leftMargin, lastRect.y + lastRect.height + 5, Screen.width - leftMargin * 2, (singleLine + 2) * (_availableMoves.arraySize + 2) + singleLine + 2);
            lastRect = availableMovesListRect;
            availableMovesList.DoList(availableMovesListRect);

        }


        if (isParentObject)
        {
            if (GUI.Button(new Rect(leftMargin, lastRect.y + lastRect.height + 10, Screen.width - leftMargin * 2, singleLine), "Update Child Object Info"))
            {
                UpdateChildrenBasedOnParentInfo();
            }

        }

        #endregion Creature Available Moves List


        #region CHILD CREATURE CONTENTS
        if (isParentObject == false)
        {
            // ===== CHILD CREATURE INFORMATION HEADER ===== //
            headerRect = new Rect(leftMargin, lastRect.y + lastRect.height + headerSpace, Screen.width - leftMargin * 2, headerStyle.fontSize);
            lastRect = headerRect;
            EditorGUI.LabelField(headerRect, "Child Creature Information", headerStyle);



            // ===== CURRENT LEVEL ===== //
            Rect currentLevelRect = new Rect(lastRect.x, lastRect.y + lastRect.height + 5, lastRect.width, singleLine);
            lastRect = currentLevelRect;
            DrawInt(lastRect, _currentLevel, 100, _currentLevel.displayName, EditorGUIUtility.labelWidth);



            // ===== CURRENT HEALTH ===== //
            Rect currentHealthRect = new Rect(lastRect.x, lastRect.y + lastRect.height + 5, lastRect.width - 50, singleLine);
            lastRect = currentHealthRect;

            Rect healthSliderRect = new Rect(lastRect.x + EditorGUIUtility.labelWidth, lastRect.y + singleLine / 3,
                                            ((lastRect.x + EditorGUIUtility.labelWidth) - (_creatureDataTarget.GetMaxHealth() / 2)) * (_currentHealth.intValue / (_creatureDataTarget.GetMaxHealth() * 1.00f)),
                                             6f);

            EditorGUI.DrawRect(healthSliderRect, GetGradientFromValue(_currentHealth.intValue, _creatureDataTarget.GetMaxHealth()));
            EditorGUI.IntSlider(lastRect, _currentHealth, 0, _creatureDataTarget.GetMaxHealth(), "Current Health");
            EditorGUI.LabelField(new Rect(lastRect.x + lastRect.width + 5, lastRect.y, 50, singleLine), $"/ {_creatureDataTarget.GetMaxHealth()}");

            // ===== CURRENT EQUIP ITEM ===== //
            Rect currentItemRect = new Rect(leftMargin, lastRect.y + lastRect.height + 5, Screen.width - leftMargin * 2, singleLine);
            lastRect = currentItemRect;

            EditorGUI.PropertyField(currentItemRect, _currentItemEquipped);



            // ===== CURRENT MOVES ===== //
            Rect currentMovesListRect = new Rect(leftMargin, lastRect.y + lastRect.height + 5, Screen.width - leftMargin * 2, singleLine);
            lastRect = currentMovesListRect;
            EditorGUI.LabelField(currentMovesListRect, "Current Moves");

            //Draw the 4 rects with moves in them
            float gapHorizontal = 20;
            float gapVertical = 10;
            float moveWidth = (Screen.width - leftMargin * 2) / 2 - gapHorizontal;
            Rect move1Rect = new Rect(leftMargin, lastRect.y + lastRect.height + gapVertical, moveWidth, 50);
            Rect move2Rect = new Rect(move1Rect.x + move1Rect.width + gapHorizontal, move1Rect.y, moveWidth, 50);
            Rect move3Rect = new Rect(leftMargin, move1Rect.y + move1Rect.height + gapVertical, moveWidth, 50);
            Rect move4Rect = new Rect(move1Rect.x + move1Rect.width + gapHorizontal, move3Rect.y, moveWidth, 50);
            lastRect = move4Rect;

            //currentMovesList.DoList(currentMovesListRect);
            DrawMove(_currentMoves.GetArrayElementAtIndex(0), move1Rect, 0);
            DrawMove(_currentMoves.GetArrayElementAtIndex(1), move2Rect, 1);
            DrawMove(_currentMoves.GetArrayElementAtIndex(2), move3Rect, 2);
            DrawMove(_currentMoves.GetArrayElementAtIndex(3), move4Rect, 3);

            #region Child Status Condition
            // ===== STATUS CONDITIONS ===== //
            Rect statusConditionLabelRect = new Rect(leftMargin, lastRect.y + lastRect.height + 5, Screen.width - leftMargin * 2, singleLine);
            lastRect = statusConditionLabelRect;
            EditorGUI.LabelField(statusConditionLabelRect, "Current Status Conditions");


            //Display elements
            statusRect = new Rect(leftMargin, lastRect.y + lastRect.height + 5, 70, 25);
            lastRect = statusRect;
            for (int i = 0; i < _currentStatusConditions.arraySize; i++)
            {
                Rect newRect = new Rect(lastRect.x + (lastRect.width * i), lastRect.y, lastRect.width, lastRect.height);

                GUI.DrawTexture(newRect, statusIconPaths[_currentStatusConditions.GetArrayElementAtIndex(i).enumValueIndex]);
            }

            //DRAW THE + and - Buttons for adding or removing an element Typing
            
            Rect statusAddRect = new Rect(lastRect.x + lastRect.width * _currentStatusConditions.arraySize, lastRect.y, lastRect.height, lastRect.height);
            Rect statusRemoveRect = new Rect(statusAddRect.x + statusAddRect.width, lastRect.y, lastRect.height, lastRect.height);
            if (GUI.Button(statusAddRect, "+"))
            {
                statusDropdown = true;
                elementDropdown = false;
            }
            if (GUI.Button(statusRemoveRect, "-"))
            {
                statusDropdown = false;

                if (_currentStatusConditions.arraySize > 0)
                    _currentStatusConditions.arraySize -= 1;
            }
            #endregion Child Status Condition

          
        }

        #endregion CHILD CREATURE CONTENTS



        // ===== CREATURE ELEMENTS DROPDOWN ===== //
        Rect selectionRect = new Rect();
        if (elementDropdown == true)
        {
            int currentSelected = -1;
            int selectionWidth = 250;
            selectionRect = new Rect(elementsRect.x - (selectionWidth / 4), elementsRect.y + elementsRect.height, selectionWidth, 200);

            EditorGUI.DrawRect(selectionRect, buttonNormalColor);
            currentSelected = GUI.SelectionGrid(selectionRect, currentSelected, elementIconPaths, 3, buttonStyle);

            
            if (currentSelected != -1)
            {
                bool alreadyContainsElement = false;
                elementDropdown = false;

                //Check to see if contains element already
                for(int i = 0; i < _elementalType.arraySize; i++)
                {
                    if (_elementalType.GetArrayElementAtIndex(i).enumValueIndex == currentSelected) alreadyContainsElement = true;
                }

                if (!alreadyContainsElement)
                {
                    _elementalType.arraySize = _elementalType.arraySize + 1;
                    _elementalType.GetArrayElementAtIndex(_elementalType.arraySize - 1).enumValueFlag = currentSelected;
                }
                
            }
        }

        // ===== CREATURE STATUS DROPDOWN ===== //
        selectionRect = new Rect();
        if (statusDropdown == true)
        {
            int currentSelected = -1;
            int selectionWidth = 250;
            float x = Mathf.Max(statusRect.x - (selectionWidth / 4), leftMargin);
            selectionRect = new Rect(x, statusRect.y + statusRect.height, selectionWidth, 100);

            EditorGUI.DrawRect(selectionRect, buttonNormalColor);
            currentSelected = GUI.SelectionGrid(selectionRect, currentSelected, statusIconPaths, 3, buttonStyle);


            if (currentSelected != -1)
            {
                bool alreadyContainsStatus = false;
                elementDropdown = false;

                //Check to see if contains element already
                for (int i = 0; i < _currentStatusConditions.arraySize; i++)
                {
                    if (_currentStatusConditions.GetArrayElementAtIndex(i).enumValueIndex == currentSelected) alreadyContainsStatus = true;
                }

                if (!alreadyContainsStatus)
                {
                    _currentStatusConditions.arraySize = _currentStatusConditions.arraySize + 1;
                    _currentStatusConditions.GetArrayElementAtIndex(_currentStatusConditions.arraySize - 1).enumValueFlag = currentSelected;
                }

            }
        }

        if(currentMoveDropdown == true)
        {
            DrawMoveList();
        }
       

        HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));

        // ===== CLOSE CREATURE ELEMENTS DROPDOWN ===== //
        if (e.type == EventType.MouseDown ||
           e.type == EventType.MouseUp ||
           e.type == EventType.MouseLeaveWindow)
        {
            elementDropdown = false;
            statusDropdown = false;
            currentMoveDropdown = false;
            movesInfoStruct = new MovesInfoStruct(-1, new Rect());
            availableMovesList.Select(-1);
        }


        serializedObject.ApplyModifiedProperties();

    }

    private void DrawMove(SerializedProperty _currentMoveProperty, Rect moveRect, int moveIndex)
    {
        if(_currentMoveProperty.FindPropertyRelative("move").objectReferenceValue == null && currentMoveDropdown == false)
        {
            if(GUI.Button(moveRect, "+"))
            {
                movesInfoStruct = new MovesInfoStruct(moveIndex, moveRect);
                currentMoveDropdown = true;
            }
        }
        else
        {
            EditorGUI.DrawRect(moveRect, darkGray);

            //Draw Move Icon to the left

            //Draw Move Name Up

            //Draw Move lvl Unlocked
        }
            
    }
    private void DrawMoveList()
    {
        Rect listRect = movesInfoStruct.moveRect;
        int moveIndex = movesInfoStruct.moveSlotIndex;

        //Get the available moves list length
        float scrollBarHeight = Mathf.Min(200, _availableMoves.arraySize * singleLine);
        Rect scrollBarRect = new Rect(listRect.x, listRect.y, listRect.width, scrollBarHeight);
        Rect scrollBarBgRect = new Rect(listRect.x, listRect.y, listRect.width, _availableMoves.arraySize * singleLine);
        Rect scrollViewRect = new Rect(scrollBarRect.x + 10, scrollBarRect.y, listRect.width - 20, _availableMoves.arraySize * singleLine);
        scrollPos = GUI.BeginScrollView(scrollBarRect, scrollPos, scrollViewRect, false, false);

        //Draw Background
        EditorGUI.DrawRect(scrollBarBgRect, darkGray);

        //Draw each move from the Available Moves Pool in the Parent Creature
        for(int i = 0; i < _availableMoves.arraySize; i++)
        {
            SerializedProperty moveProperty = _availableMoves.GetArrayElementAtIndex(i).FindPropertyRelative("move");

            //Add move to the list via a button
            Rect buttonRect = new Rect(scrollViewRect.x, scrollBarRect.y + (i * singleLine), scrollViewRect.width, singleLine);

            if(GUI.Button(buttonRect, ""))
            {
                currentMoveDropdown = false;
                _currentMoves.GetArrayElementAtIndex(moveIndex).FindPropertyRelative("move").objectReferenceValue = moveProperty.objectReferenceValue;
            }

            //Draw Move Number
            Rect moveNumRect = new Rect(buttonRect.x + 5, buttonRect.y, 20, singleLine);
            EditorGUI.LabelField(moveNumRect, $"{i}. ");

            Rect moveNameRect = new Rect(moveNumRect.x + moveNumRect.width + 5, buttonRect.y, 80, singleLine);
            SO_Move_Base moveDisplayed = moveProperty.objectReferenceValue as SO_Move_Base;
            if (moveDisplayed != null)
            {
                EditorGUI.LabelField(moveNameRect, moveDisplayed.moveName);

                Rect lvlRect = new Rect(moveNameRect.x + moveNameRect.width + 20, buttonRect.y, 100, singleLine);
                EditorGUI.LabelField(lvlRect, $"lvl. {_availableMoves.GetArrayElementAtIndex(i).FindPropertyRelative("moveUnlockLevel").intValue.ToString()}");
            }


        }

        GUI.EndScrollView();
    }

    private void DrawStatBar(SerializedProperty _baseProperty, SerializedProperty _multiplierProperty, string labelName, int maxValue)
    {
        int widthMultiplierVisibleSubtraction = isParentObject ? 0 : 50;
        float multiplierWidth = 35;
        int statLabelWidth = 120;
        Rect statLabelRect = new Rect(lastRect.x, lastRect.y + lastRect.height + 5, statLabelWidth, singleLine);

        //Draw Speed Slider
        lastRect.y += singleLine + 5;
        Rect statSliderRect = new Rect(statLabelRect.x + statLabelRect.width, lastRect.y, Screen.width - leftMargin * 2 - statLabelWidth - widthMultiplierVisibleSubtraction, singleLine);
        Rect statSliderDrawRect = new Rect(statSliderRect.x, statSliderRect.y + singleLine / 3, (statSliderRect.width - (maxValue / 2)) * (_baseProperty.intValue / (maxValue * 1.00f)), 6f);
        EditorGUI.LabelField(statLabelRect, labelName);
        EditorGUI.DrawRect(statSliderDrawRect, GetGradientFromValue(_baseProperty.intValue, maxValue));

        DrawSlider(statSliderRect, statSliderDrawRect, _baseProperty);
        if (!isParentObject)
        {
            _multiplierProperty.floatValue = EditorGUI.FloatField(new Rect(Screen.width - leftMargin - multiplierWidth, lastRect.y, multiplierWidth, singleLine), _multiplierProperty.floatValue);
            if(_multiplierProperty.floatValue != 1) EditorGUI.LabelField(new Rect(statSliderRect.x + statSliderDrawRect.width + 30, statSliderRect.y, 100, singleLine), $"({_baseProperty.intValue * _multiplierProperty.floatValue})", grayedOutStyle);
        }
    }

    private void DrawInt(Rect rect, SerializedProperty property, int maxValue, string labelString, float labelWidth)
    {
        rect.width = Screen.width - leftMargin * 2;
        GUIStyle style = new GUIStyle(GUI.skin.textField);
        style.alignment = TextAnchor.MiddleCenter;
        Event evnt = Event.current;
        float endOfScreenX = rect.width;
        float buttonSize = 20;

        Rect labelRect = new Rect(rect.x, rect.y, labelWidth, rect.height);
        Rect minusButtonRect = new Rect(rect.x + labelRect.width, rect.y, buttonSize, buttonSize);

        //To keep the int field from extending if the inspector window is too narrow
        float endOfScreenDifference = (rect.x + labelRect.width + minusButtonRect.width) - endOfScreenX;
        float subtractEndOfScreenX = rect.x + labelRect.width + minusButtonRect.width > endOfScreenX ? endOfScreenDifference : 0;
        Rect intFieldRect = new Rect(rect.x + labelRect.width + minusButtonRect.width, rect.y, EditorGUIUtility.fieldWidth - subtractEndOfScreenX, rect.height);
        Rect plusButtonRect = new Rect(intFieldRect.x + intFieldRect.width, rect.y, 20, 20);

        //DRAWING CONTENT ON SCREEN
        EditorGUI.LabelField(rect, labelString);

        property.intValue = EditorGUI.IntField(intFieldRect, property.intValue, style);

        #region Drag Contents
        //Gets the action we're doing with out mouse on this element
        //Gets an ID for a control that cannot receive keyboard focus (A button)
        
        int dragControlID = GUIUtility.GetControlID(FocusType.Passive, labelRect);
        int value = property.intValue;

        switch(evnt.GetTypeForControl(dragControlID))
        {
            case EventType.MouseDown:
                if(labelRect.Contains(evnt.mousePosition))
                {
                    GUIUtility.hotControl = dragControlID;
                    dragStartX = evnt.mousePosition.x;
                    dragStartValue = value;
                    evnt.Use();
                }
                break;
            case EventType.MouseDrag:
                if(GUIUtility.hotControl == dragControlID)
                {
                    float delta = evnt.mousePosition.x - dragStartX;
                    int sensitivity = (int)dragStartValue + Mathf.RoundToInt(delta * 0.2f);
                    value = sensitivity;
                    evnt.Use();
                }
                break;
            case EventType.MouseUp:
                if(GUIUtility.hotControl == dragControlID)
                {
                    GUIUtility.hotControl = 0;
                    evnt.Use();
                }
                break;
        }

        //Change the mouse cursor if it's over the label rect
        if(labelRect.Contains(evnt.mousePosition))
        {
            EditorGUIUtility.AddCursorRect(new Rect(0, 0, 500, 500), MouseCursor.SlideArrow);
        }

        #endregion


        if (GUI.Button(minusButtonRect, "-"))
        {
            value--;
            Event.current.Use();
        }
        if (GUI.Button(plusButtonRect, "+"))
        {
            value++;
            Event.current.Use();
        }

        //Clamp so it doesn't go below 0
        property.intValue = Mathf.Clamp(value, 0, maxValue);
    }

    private void DrawTexture(Rect rect, SerializedProperty property, bool dropDownToAffect)
    {
        if (dropDownToAffect || !isInEditMode)
        {
            Sprite tex = property.objectReferenceValue as Sprite;
            if (tex == null)
            {
                EditorGUI.DrawRect(rect, darkGray);
                return;
            }
            GUI.DrawTexture(rect, tex.texture);
        }
        else
        {
            property.objectReferenceValue = EditorGUI.ObjectField(rect, property.objectReferenceValue, typeof(Sprite), false) as Sprite;
        }
    }
    private void DrawSlider(Rect sliderRect, Rect barRect, SerializedProperty property)
    {
        if(isInEditMode)
        {
            EditorGUI.PropertyField(sliderRect, property, new GUIContent(""));
        }
        else
        {
            Rect newRect = new Rect(barRect.x + barRect.width + 5, sliderRect.y, 100, singleLine);
            EditorGUI.LabelField(newRect, property.intValue.ToString());
        }
        
    }

    private Color GetGradientFromValue(int value, int maxValue)
    {
        return statsGradient.Evaluate(value * 1.00f / maxValue * 1.00f);
    }


    private void UpdateChildrenBasedOnParentInfo()
    {
        _creatureDataTarget.UpdateChildrenInfo();
    }

    //Update preview with the front sprite image
    public override Texture2D RenderStaticPreview(string assetPath, Object[] subAssets, int width, int height)
    {
        SO_CreatureData creature = (SO_CreatureData)target;

        if (creature == null || creature.frontSprite == null) return null;

        //The texture we create should be a supported format
        Texture2D tex = new Texture2D(width, height);

        //Copies the sprite data from Front Sprite and applies it to the texture
        if(AssetPreview.GetAssetPreview(creature.frontSprite) == null) return null;
        EditorUtility.CopySerialized(AssetPreview.GetAssetPreview(creature.frontSprite), tex);
       
        return tex;
    }

}
