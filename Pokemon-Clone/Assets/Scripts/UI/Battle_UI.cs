using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// This is on the Canvas object in the Battle Scene. Manages the display of text for moves to do
/// </summary>


public struct UITextQueueClass
{
    public string uiText;
    public float timeOnScreen;

    public UITextQueueClass(string newText, float newTimeOnScreen)
    {
        uiText = newText;
        timeOnScreen = newTimeOnScreen; 
    }
}

public class Battle_UI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI debugText;
    [SerializeField] private List<UITextQueueClass> uiTextQueue;
    private IEnumerator showTextCoroutine;

    private void Awake()
    {
        uiTextQueue = new List<UITextQueueClass>();
        GameManager.Instance.EventSender.onUpdateBattleTextEvent.AddListener(UpdateDebugText);    
    }

    private void OnDisable()
    {
        GameManager.Instance.EventSender.onUpdateBattleTextEvent.RemoveAllListeners();
    }

    public void UpdateDebugText(string text, float timeOnScreen)
    {
        UITextQueueClass newTextIndex = new UITextQueueClass(text, timeOnScreen);

        uiTextQueue.Add(newTextIndex);

        if (showTextCoroutine == null)
        {
            showTextCoroutine = UITextDisplayCoroutine();
            StartCoroutine(showTextCoroutine);
        }
    }

    private IEnumerator UITextDisplayCoroutine()
    {
        while(uiTextQueue.Count > 0)
        {
            UITextQueueClass currentText = uiTextQueue[0];

            debugText.text = currentText.uiText;

            //If -1 was inputted, wait until the next UI prompt appears on screen
            //Can be used for waiting for player input
            if(currentText.timeOnScreen == -1)
            {
                int currentQueueCount = GetUIQueueCount();

                yield return new WaitUntil(() => currentQueueCount != GetUIQueueCount());
            }
            else
            {
                //else just wait for the amount of time
                yield return new WaitForSeconds(currentText.timeOnScreen);
            }
                

            uiTextQueue.RemoveAt(0);
        }

        showTextCoroutine = null;
        
    }


    public List<UITextQueueClass> GetUIQueue()
    {
        return uiTextQueue;
    }

    public int GetUIQueueCount()
    {
        return uiTextQueue.Count;
    }

}
