using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Mor.Inventory;
using Mor.dialogue;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
public static class EventHandel
{
    /// <summary>
    /// 更新背包UI
    /// </summary>
    public static event Action<InventoryLocation, List<InventoryItem>> UpDataInventoryUI;
    /// <summary>
    /// 调用更新背包UI
    /// </summary>
    /// <param name="location">要更新的容器位置</param>
    /// <param name="inventoryItems">存储物品的列表</param>
    public static void CallUpDataInventoryUI(InventoryLocation location, List<InventoryItem> inventoryItems)
    {
        UpDataInventoryUI?.Invoke(location, inventoryItems);
    }
    /// <summary>
    /// 在场景中生成物品
    /// </summary>
    public static event Action<Vector3, int> InstantiateItemInScene;
    /// <summary>
    /// 调用在场景中生成物品
    /// </summary>
    /// <param name="position">物品生成的位置</param>
    /// <param name="id">物品的ID</param>
    public static void CallInstantiateItemInScene(Vector3 position, int id)
    {
        InstantiateItemInScene?.Invoke(position, id);
    }
    /// <summary>
    /// 从背包丢弃物品到场景
    /// </summary>
    public static event Action<Vector3, int, ItemType> DropItemInScene;
    /// <summary>
    /// 调用从背包丢弃物品到场景
    /// </summary>
    /// <param name="position">物品生成的位置</param>
    /// <param name="id">物品的ID</param>
    /// <param name="itemType">物品类型</param>
    public static void CallDropItemInScene(Vector3 position, int id, ItemType itemType)
    {
        DropItemInScene?.Invoke(position, id, itemType);
    }
    /// <summary>
    /// 获取物品在背包中的索引
    /// </summary>
    public static event Action<int> GetItemIndex;
    /// <summary>
    /// 调用获取物品在背包中的索引
    /// </summary>
    /// <param name="index">物品索引</param>
    public static void CallGetItemIndex(int index)
    {
        GetItemIndex?.Invoke(index);
    }
    /// <summary>
    /// 物品槽选择切换
    /// </summary>
    public static event Action<ItemDetails, bool> OnSelectSlot;
    /// <summary>
    /// 调用物品槽选择切换
    /// </summary>
    /// <param name="itemDetails">物品的详细信息</param>
    /// <param name="isSelect">物品是否被选中</param>
    public static void CallOnSelectSlot(ItemDetails itemDetails, bool isSelect)
    {
        OnSelectSlot?.Invoke(itemDetails, isSelect);
    }
    /// <summary>
    /// 传递游戏时间的小时和分钟信息
    /// </summary>
    public static event Action<int, int> HMInformation;
    /// <summary>
    /// 调用传递游戏时间的小时和分钟信息
    /// </summary>
    /// <param name="minutes">游戏分钟</param>
    /// <param name="hours">游戏小时</param>
    public static void CallHMInformation(int minutes, int hours)
    {
        HMInformation?.Invoke(minutes, hours);
    }
    /// <summary>
    /// 传递游戏天数和季节信息
    /// </summary>
    public static event Action<int, Season> HSInformation;
    /// <summary>
    /// 调用传递游戏天数和季节信息
    /// </summary>
    /// <param name="day">天数</param>
    /// <param name="season">季节</param>
    public static void CallHSInforamtion(int day, Season season)
    {
        HSInformation?.Invoke(day, season);
    }
    /// <summary>
    /// 传递游戏分钟、小时、天数和季节信息
    /// </summary>
    public static event Action<int, int, int, Season> MHDSInformation;
    /// <summary>
    /// 调用传递游戏分钟、小时、天数和季节信息
    /// </summary>
    /// <param name="minutes">分钟</param>
    /// <param name="hours">小时</param>
    /// <param name="day">天数</param>
    /// <param name="season">季节</param>
    public static void CallMHDSInformation(int minutes, int hours, int day, Season season)
    {
        MHDSInformation?.Invoke(minutes, hours, day, season);
    }
    /// <summary>
    /// 传递游戏小时、天数、月份、年份和季节信息
    /// </summary>
    public static event Action<int, int, int, int, Season> HDMYSInformation;
    /// <summary>
    /// 调用传递游戏小时、天数、月份、年份和季节信息
    /// </summary>
    /// <param name="hours">小时</param>
    /// <param name="days">天数</param>
    /// <param name="months">月份</param>
    /// <param name="years">年份</param>
    /// <param name="season">季节</param>
    public static void CallHDMYSInformation(int hours, int days, int months, int years, Season season)
    {
        HDMYSInformation?.Invoke(hours, days, months, years, season);
    }
    /// <summary>
    /// 场景切换事件
    /// </summary>
    public static event Action<string, Vector3> SceneChange;
    /// <summary>
    /// 调用场景切换
    /// </summary>
    /// <param name="sceneName">要去的场景名</param>
    /// <param name="Position">要去的位置</param>
    public static void CallSceneChange(string sceneName, Vector3 Position)
    {
        SceneChange?.Invoke(sceneName, Position);
    }
    /// <summary>
    /// 场景卸载前事件
    /// </summary>
    public static event Action BeforeSceneUnLoad;
    /// <summary>
    /// 调用场景卸载前事件
    /// </summary>
    public static void CallBeforeSceneUnLoad()
    {
        BeforeSceneUnLoad?.Invoke();
    }
    /// <summary>
    /// 场景加载后事件
    /// </summary>
    public static event Action AfterSceneLoad;
    /// <summary>
    /// 调用场景加载后事件
    /// </summary>
    public static void CallAfterSceneLoad()
    {
        AfterSceneLoad?.Invoke();
    }
    /// <summary>
    /// 位置改变事件
    /// </summary>
    public static event Action<Vector3> PositionChange;
    /// <summary>
    /// 调用位置改变事件
    /// </summary>
    /// <param name="vector3">要移动到的位置</param>
    public static void CallPositionChange(Vector3 vector3)
    {
        PositionChange?.Invoke(vector3);
    }
    /// <summary>
    /// 鼠标点击事件
    /// </summary>
    public static event Action<Vector3, ItemDetails> MouseClickEvent;
    /// <summary>
    /// 调用鼠标点击事件
    /// </summary>
    /// <param name="Mousepos">鼠标位置</param>
    /// <param name="itemDetails">点击物品信息</param>
    public static void CallMouseClickEvent(Vector3 Mousepos, ItemDetails itemDetails)
    {
        MouseClickEvent?.Invoke(Mousepos, itemDetails);
    }
    /// <summary>
    /// 动画播放后执行动作事件
    /// </summary>
    public static event Action<Vector3, ItemDetails> ExecuteActionAfterAnimation;
    /// <summary>
    /// 调用动画播放后执行动作事件
    /// </summary>
    /// <param name="Mousepos">鼠标位置</param>
    /// <param name="itemDetails">物品的详细信息</param>
    public static void CallExecuteActionAfterAnimation(Vector3 Mousepos, ItemDetails itemDetails)
    {
        ExecuteActionAfterAnimation?.Invoke(Mousepos, itemDetails);
    }
    /// <summary>
    /// 种植种子事件
    /// </summary>
    public static event Action<int, TileItems> PlantSeedEvent;
    /// <summary>
    /// 调用种植种子事件
    /// </summary>
    /// <param name="itemID">种子ID</param>
    /// <param name="tileItems">当前地块信息</param>
    public static void CallPlantSeedEvent(int itemID, TileItems tileItems)
    {
        PlantSeedEvent?.Invoke(itemID, tileItems);
    }
    /// <summary>
    /// 在玩家位置收获作物事件
    /// </summary>
    public static event Action<int> HarvestAtPlayerPosition;
    /// <summary>
    /// 调用在玩家位置收获作物事件
    /// </summary>
    /// <param name="harvestItemID">收获的物品ID</param>
    public static void CallHarvestAtPlayerPosition(int harvestItemID)
    {
        HarvestAtPlayerPosition?.Invoke(harvestItemID);
    }
    /// <summary>
    /// 刷新当前地图
    /// </summary>
    public static event Action RefashCurrentMap;
    /// <summary>
    /// 调用刷新当前地图
    /// </summary>
    public static void CallRefashCurrentMap()
    {
        RefashCurrentMap?.Invoke();
    }
    /// <summary>
    /// 粒子特效事件
    /// </summary>
    public static event Action<ParticaleEffect, Vector3> ParticleEffectEvent;
    /// <summary>
    /// 调用粒子特效事件
    /// </summary>
    /// <param name="particaleEffect">粒子类型</param>
    /// <param name="EffectPos">特效生成位置</param>
    public static void CallParticleEffectEven(ParticaleEffect particaleEffect, Vector3 EffectPos)
    {
        ParticleEffectEvent?.Invoke(particaleEffect, EffectPos);
    }
    /// <summary>
    /// 游戏开始时生成物体事件
    /// </summary>
    public static event Action GenerateObjAtStart;
    /// <summary>
    /// 调用游戏开始时生成物体事件
    /// </summary>
    public static void CallGenerateObjAtStart()
    {
        GenerateObjAtStart?.Invoke();
    }
    /// <summary>
    /// 对话数据UI显示事件
    /// </summary>
    public static event Action<DialogueData> DialogueDataEvent;
    /// <summary>
    /// 调用对话数据UI显示事件
    /// </summary>
    /// <param name="dialogueData">对话信息</param>
    public static void CallDialogueDataEvent(DialogueData dialogueData)
    {
        DialogueDataEvent?.Invoke(dialogueData);
    }
   
    /// <summary>
    /// 打开基础容器事件（商店/箱子）
    /// </summary>
    public static event Action<SlotType, InventoryBag_SO> BaseBagOpenEvent;
    /// <summary>
    /// 调用打开基础容器事件
    /// </summary>
    /// <param name="slotType">容器类型</param>
    /// <param name="baseBag">物品数据</param>
    public static void CallBaseBagEvent(SlotType slotType, InventoryBag_SO baseBag)
    {
        BaseBagOpenEvent?.Invoke(slotType, baseBag);
    }
    /// <summary>
    /// 关闭基础容器事件（商店/箱子）
    /// </summary>
    public static event Action<SlotType, InventoryBag_SO> BaseBagCloseEvent;
    /// <summary>
    /// 调用关闭基础容器事件
    /// </summary>
    /// <param name="slotType">容器类型</param>
    /// <param name="baseBag">物品数据</param>
    public static void CallBaseCloseBagEvent(SlotType slotType, InventoryBag_SO baseBag)
    {
        BaseBagCloseEvent?.Invoke(slotType, baseBag);
    }
    /// <summary>
    /// 改变游戏状态事件
    /// </summary>
    public static event Action<GameState> ChangeGameState;
    /// <summary>
    /// 调用改变游戏状态事件
    /// </summary>
    /// <param name="gameState">游戏状态</param>
    public static void CallChangeGameState(GameState gameState)
    {
        ChangeGameState?.Invoke(gameState);
    }
    /// <summary>
    /// 出售物品事件
    /// </summary>
    public static event Action<ItemDetails, bool> SellItem;
    /// <summary>
    /// 调用出售物品事件
    /// </summary>
    /// <param name="itemDetails">物品的详细信息</param>
    /// <param name="isSell">买入/卖出</param>
    public static void CallSellItem(ItemDetails itemDetails, bool isSell)
    {
        SellItem?.Invoke(itemDetails, isSell);
    }
    /// <summary>
    /// 提示信息事件
    /// </summary>
    public static event Action<string> PromptingInformation;
    /// <summary>
    /// 调用提示信息事件
    /// </summary>
    /// <param name="promptingInfo">提示信息</param>
    public static void CallPromptingInformation(string promptingInfo)
    {
        PromptingInformation?.Invoke(promptingInfo);
    }

    /// <summary>
    /// 建造家具事件
    /// </summary>
    public static event Action<int, Vector3> BuildFurnitue;
    /// <summary>
    /// 调用建造家具事件
    /// </summary>
    /// <param name="bluePrintID">蓝图ID</param>
    /// <param name="mousePos">鼠标位置</param>
    public static void CallBuildFurnitue(int bluePrintID, Vector3 mousePos)
    {
        BuildFurnitue?.Invoke(bluePrintID, mousePos);
    }
    /// <summary>
    /// 获取当前打开的箱子中的物品数据事件
    /// </summary>
    public static event Action<InventoryBag_SO> GetBoxData;
    /// <summary>
    /// 调用获取箱子数据事件
    /// </summary>
    /// <param name="boxData">箱子物品数据</param>
    public static void CallGetBoxData(InventoryBag_SO boxData)
    {
        GetBoxData?.Invoke(boxData);
    }
    /// <summary>
    /// 根据当前时间与季节切换灯光事件
    /// </summary>
    public static event Action<Season, LightSwitch, float> GetLightChangeTime;
    /// <summary>
    /// 调用根据时间切换灯光事件
    /// </summary>
    /// <param name="season">当前季节</param>
    /// <param name="lightSwitch">灯光模式</param>
    /// <param name="timeDuration">切换到下一模式的时间</param>
    public static void CallGetLightChangeTime(Season season, LightSwitch lightSwitch, float timeDuration)
    {
        GetLightChangeTime?.Invoke(season, lightSwitch, timeDuration);
    }
    /// <summary>
    /// 播放音效事件
    /// </summary>
    public static event Action<AudioDetails> StartEffectAudio;
    /// <summary>
    /// 调用播放音效事件
    /// </summary>
    /// <param name="audioDetails">对应的音效信息</param>
    public static void CallStartEffectAudio(AudioDetails audioDetails)
    {
        StartEffectAudio?.Invoke(audioDetails);
    }
    /// <summary>
    /// 通过音效名称获取音效详情事件
    /// </summary>
    public static event Action<SoundName> GetAudioDetailsBbySoundName;
    /// <summary>
    /// 调用通过音效名称获取音效详情事件
    /// </summary>
    /// <param name="soundName">音效名</param>
    public static void CallGetAudioDetailsBbySoundName(SoundName soundName)
    {
        GetAudioDetailsBbySoundName?.Invoke(soundName);
    }
    /// <summary>
    /// 游戏正式开始/重新开始事件
    /// </summary>
    public static event Action<bool> GameSatrt;
    /// <summary>
    /// 调用游戏正式开始/重新开始事件
    /// </summary>
    /// <param name="gameStart">Timeline是否播放</param>
    public static void CallGameStart(bool gameStart)
    {
        GameSatrt?.Invoke(gameStart);
    }
    /// <summary>
    /// 开始新游戏事件
    /// </summary>
    public static event Action<int> StartNewGame;
    /// <summary>
    /// 调用开始新游戏事件
    /// </summary>
    /// <param name="index">存档索引</param>
    public static void CallStartNewGame(int index)
    {
        StartNewGame?.Invoke(index);
    }
    /// <summary>
    /// 退出游戏事件
    /// </summary>
    public static event Action EndGame;
    /// <summary>
    /// 调用退出游戏事件
    /// </summary>
    public static void CallEndGame()
    {
        EndGame?.Invoke();
    }
    /// <summary>
    /// 背包打开/关闭事件
    /// </summary>
    public static event Action<bool> BagIsOpen;
    /// <summary>
    /// 调用背包打开/关闭事件
    /// </summary>
    /// <param name="isOpen">背包是否打开</param>
    public static void CallBagIsOpen(bool isOpen)
    {
        BagIsOpen?.Invoke(isOpen);
    }
    /// <summary>
    /// 根据天气切换灯光事件
    /// </summary>
    public static event Action<Season, LightSwitch> ChangeLightByWeather;
    /// <summary>
    /// 调用根据天气切换灯光事件
    /// </summary>
    /// <param name="season">当前季节</param>
    /// <param name="currentWeather">当前天气</param>
    public static void CallChangeLightByWeather(Season season, LightSwitch currentWeather)
    {
        ChangeLightByWeather?.Invoke(season, currentWeather);
    }
    /// <summary>
    /// 根据天气切换音效事件
    /// </summary>
    public static event Action<Weathers> ChangeAudioByWeather;
    /// <summary>
    /// 调用根据天气切换音效事件
    /// </summary>
    /// <param name="weather">天气类型</param>
    public static void CallChangeAudioByWeather(Weathers weather)
    {
        ChangeAudioByWeather?.Invoke(weather);
    }
    /// <summary>
    /// 任务数据事件
    /// </summary>
    public static event Action<MissionData> MissionDataEvent;
    /// <summary>
    /// 调用任务数据事件
    /// </summary>
    /// <param name="missionData">任务数据</param>
    public static void CallMissionDataEvent(MissionData missionData)
    {
        MissionDataEvent?.Invoke(missionData);
    }
    /// <summary>
    /// 获取背包数据事件
    /// </summary>
    public static event Action<InventoryBag_SO> GetBagData;
    /// <summary>
    /// 调用获取背包数据事件
    /// </summary>
    /// <param name="bagData">背包数据</param>
    public static void CallGetBagData(InventoryBag_SO bagData)
    {
        GetBagData?.Invoke(bagData);
    }
    /// <summary>
    /// Npc对话次数事件
    /// </summary>
    public static event Action<string,int> DialogueNumber;
    /// <summary>
    /// 呼叫Npc对话次数事件
    /// </summary>
    /// <param name="number">Npc对话次数</param>
    public static void CallDialogueNumber(string name,int number)
    {
        DialogueNumber?.Invoke(name,number);
    }
}