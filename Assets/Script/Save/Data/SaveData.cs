using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Mor.Save
{
    public class SaveData
    {
        //角色背包数据以及箱子物品数据
        public Dictionary<string, List<InventoryItem>> sceneInventoryDict = new Dictionary<string, List<InventoryItem>>();
        //场景掉落物数据
        public Dictionary<string, List<SceneItem>> sceneInformationDict = new Dictionary<string, List<SceneItem>>();
        //场景家具数据
        public Dictionary<string, List<SceneFurniture>> sceneFurnitureInDict = new Dictionary<string, List<SceneFurniture>>();
        //游戏时间数据
        public Dictionary<string, int> gameTimeDict = new Dictionary<string, int>();
        //场景瓦片信息
        public Dictionary<string, TileItems> tileDetailsDict = new Dictionary<string, TileItems>();
        //游戏场景是否是第一次加载
        public Dictionary<string, bool> fristLoadSceneDict = new Dictionary<string, bool>();
        //游戏角色坐标
        public Dictionary<string, SerializableVector3> sceneCharacterPos = new Dictionary<string, SerializableVector3>();
        //玩家金钱数量
        public int playerCont;
        //游戏当前场景
        public string gameCurrentScene;
        //NPC数据
        public string targetScene;
        public string currentScene;
        public bool interactable;
        public int animationInstanceID;
        //TimeLine播放情况
        public bool TimeLineIsDone;
        //天气数据
        public bool isRaining;
        public bool isSnowing;
        public float rainProbability;
        public float snowProbability;
        public int lastRainDay;
        public int lastSnowDay;
        public int currentRainSeason;
        public int currentSnowSeason;
    }
}

