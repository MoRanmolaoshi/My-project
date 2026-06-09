using Mor.dialogue;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "DataSO/dialogueDataSO")]
public class DialogueDataSO : ScriptableObject
{
    public List<DialogueData> dialogueDatas = new List<DialogueData>();
    public bool canShop;    //是否可以打开商店
    public bool isOver;     //确保对话已经被播放过了
    public bool onlyOnce;   //确保对话只能被播放一次
}
