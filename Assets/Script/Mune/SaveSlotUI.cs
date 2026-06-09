using Mor.Save;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public class SaveSlotUI : MonoBehaviour
{
    public Text GameTime;
    public Text GameScene;
    private SaveSlot currentSaveSlot;

    private int index => transform.GetSiblingIndex();
    private Button GameStart;
    private void Awake()
    {
        GameStart = GetComponent<Button>();
    }
    private void OnEnable()
    {
        GameStart.onClick.AddListener(LoadScene);
        SetTextToUI();
    }
    private void SetTextToUI()
    {
        currentSaveSlot = SaveManager.Instance.saveSlots[index];
        if (currentSaveSlot != null)
        {  
            GameTime.text = currentSaveSlot.UITimeText;
            GameScene.text = currentSaveSlot.UISceneText;
        }
        else
        {
            GameTime.text = "新的存档";
            GameScene.text = "新的存档";
        }
    }
    public void LoadScene()
    {
        if(currentSaveSlot != null)
        {
            SaveManager.Instance.Load(index);
        }
        else //开始新游戏
        {
            Debug.Log("新游戏");
            EventHandel.CallStartNewGame(index);
        }
    }
}
