using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCManager : Singleton<NPCManager>
{
    public List<SceneRouteDataList_SO> sceneRouteDateList;
    public List<NPCItems> npcPositionList;

    private Dictionary<string, SceneChangePath> sceneRouteDict = new Dictionary<string, SceneChangePath>();
    public Dictionary<string,int> NpcDialogueCount = new Dictionary<string, int>();

    protected override void Awake()
    {
        base.Awake();

        InitSceneRouteDict();
    }

    private void OnEnable()
    {
        EventHandel.StartNewGame += OnStartNewGameEvent;
        EventHandel.DialogueNumber += GetDialogueNumber;
    }

    private void OnDisable()
    {
        EventHandel.StartNewGame -= OnStartNewGameEvent;
        EventHandel.DialogueNumber -= GetDialogueNumber;
    }

    private void GetDialogueNumber(string name,int number)
    {
        if(NpcDialogueCount.ContainsKey(name))
        {
            NpcDialogueCount[name] = number;
        }
        else
        {
            NpcDialogueCount.Add(name,number);
        }
    }


    private void OnStartNewGameEvent(int obj)
    {
        foreach (var character in npcPositionList)
        {
            character.NPC.position = character.startPos;
            character.NPC.GetComponent<NPCMovement>().currentScene = character.startScene;
        }
    }

    /// <summary>
    /// 初始化路径字典
    /// </summary>
    private void InitSceneRouteDict()
    {
        if(sceneRouteDateList.Count > 0)
        {
            foreach(var sceneRouteDate in sceneRouteDateList)
            {
                 if (sceneRouteDate.sceneRouteList.Count > 0)
                 {
                    foreach (var route in sceneRouteDate.sceneRouteList)
                    {
                        var key = route.startScene + route.endScene;

                        if (sceneRouteDict.ContainsKey(key))
                            continue;
                        sceneRouteDict.Add(key, route);
                    }
                }
            }
        }
       
    }

    /// <summary>
    /// 获得两个场景间的路径
    /// </summary>
    /// <param name="fromSceneName">起始场景</param>
    /// <param name="gotoSceneName">目标场景</param>
    /// <returns></returns>
    public SceneChangePath GetSceneRoute(string fromSceneName, string gotoSceneName)
    {
        return sceneRouteDict[fromSceneName + gotoSceneName];
    }
}
