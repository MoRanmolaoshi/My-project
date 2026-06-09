using Mor.Save;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
#if UNITY_EDITOR
using UnityEditor;
#endif
namespace Mor.Inventory
{
    public class Inventorymanager : Singleton<Inventorymanager>, ISavable
    {
        public Dictionary<string, List<InventoryItem>> sceneBoxDict = new Dictionary<string, List<InventoryItem>>();
        private int currentIndex;
        // 物品堆叠的最大数量
        private const int MaxItemStack = 64;
        [Header("物品数据列表")]
        public ItemDataList_SO itemDataList_SO;
        [Header("玩家背包模板")]
        public InventoryBag_SO playerBagTmplet;
        public InventoryBag_SO playerBag;
        public InventoryBag_SO currentBox;
        [Header("玩家金钱")]
        public int playerCost;
        private int targetIndex;
        private int fromIndex;
        [Header("蓝图数据")]
        public BluePrintData_SO BluePrintData;
        public string Guid => GetComponent<DataGuid>().guid;

        private void OnEnable()
        {
            EventHandel.DropItemInScene += DropItemInScene;
            EventHandel.GetItemIndex += GetItemIndex;
            EventHandel.BuildFurnitue += BuildFurnitue;
            EventHandel.HarvestAtPlayerPosition += HarvestAtPlayerPosition;
            EventHandel.GetBoxData += GetCurrentBoxData;
            EventHandel.StartNewGame += StartNewGame;
            EventHandel.MissionDataEvent += GetMission;
        }
        private void OnDisable()
        {
            EventHandel.DropItemInScene -= DropItemInScene;
            EventHandel.GetItemIndex -= GetItemIndex;
            EventHandel.HarvestAtPlayerPosition -= HarvestAtPlayerPosition;
            EventHandel.BuildFurnitue -= BuildFurnitue;
            EventHandel.GetBoxData -= GetCurrentBoxData;
            EventHandel.StartNewGame -= StartNewGame;
            EventHandel.MissionDataEvent -= GetMission;
        }
        
        private void Start()
        {
            //EventHandel.CallUpDataInventoryUI(InventoryLocation.playerBag, playerBag.itemList);
            ISavable iSavable = this;
            iSavable.RegistSavable();
        }
        /// <summary>
        /// 通过ID获取物品信息
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public ItemDetails GetItemDetails(int ID)
        {
            return itemDataList_SO.itemDetailsList.Find(i => i.itemID == ID);
        }
        private void HarvestAtPlayerPosition(int produceItemID)
        {
            AddItemData(produceItemID, 1,playerBag);
            EventHandel.CallUpDataInventoryUI(InventoryLocation.playerBag, playerBag.itemList);
        }
        /// <summary>
        /// 建造家具，先检查是否有足够的材料，若有则移除材料并添加家具到背包
        /// </summary>
        /// <param name="bluePrintID">蓝图ID</param>
        /// <param name="arg2"></param>
        private void BuildFurnitue(int bluePrintID, Vector3 arg2)
        {
            BluePrint bluePrint = BluePrintData.GetBluePrintFromID(bluePrintID);
            foreach (var material in bluePrint.materials)
            {
                RemoveItemFromTotalBag(material.itemID, material.itemAmount, playerBag);
            }
            RemoveItem(bluePrintID, 1, playerBag);
        }
        private void GetCurrentBoxData(InventoryBag_SO boxData)
        {
            currentBox = boxData;
        }
        private void StartNewGame(int index)
        {
            playerBag = Instantiate(playerBagTmplet);
            playerCost = Setting.startCoin;
            sceneBoxDict.Clear();
            EventHandel.CallUpDataInventoryUI(InventoryLocation.playerBag, playerBag.itemList);
        }
        /// <summary>
        /// 添加物品到背包
        /// </summary>
        /// <param name="item"></param>
        /// <param name="toDestory">是否销毁掉落物</param>
        public void AddItem(Item item, bool toDestory)
        {
            AddItemData(item.itemID, 1,playerBag);
            EventHandel.CallUpDataInventoryUI(InventoryLocation.playerBag, playerBag.itemList);
            //Debug.Log(GetItemDetails(item.itemID).itemID + "Name:" + GetItemDetails(item.itemID).itemName);

            if (toDestory)
            {
                Destroy(item.gameObject);
            }
        }
        /// <summary>
        /// 检查容器中第一个空位
        /// </summary>
        /// <returns></returns>
        public int CheckBagCapacity(InventoryBag_SO currentInventor)
        {
            for (int i = 0; i < currentInventor.itemList.Count; i++)
            {
                if (currentInventor.itemList[i].itemID == 0)
                    return i;
            }
            return -1;
        }
        /// <summary>
        /// 检查背包是否有空间接受指定物品
        /// </summary>
        public bool CanAcceptItem(int itemID, InventoryBag_SO bag)
        {
            foreach (var item in bag.itemList)
            {
                if (item.itemID == 0) return true;
                if (item.itemID == itemID && item.itemAmount < MaxItemStack) return true;
            }
            return false;
        }
        
        /// <summary>
        /// 从指定索引开始寻找指定ID的物品
        /// </summary>
        /// <param name="ID">物品ID</param>
        /// <param name="i">起始索引</param>
        /// <returns></returns>
        public int GetItemIndexInBag(int ID, int i)
        {
            int e;
            for (e = i; e < playerBag.itemList.Count; e++)
            {
                if (playerBag.itemList[e].itemID == ID)
                    return e;
            }
            return -1;
        }
      
        /// <summary>
        /// 添加指定数量的物品，会先尝试填充已有堆叠，再放入空位
        /// </summary>
        /// <param name="itemID">物品ID</param>
        /// <param name="addAmount">要添加的数量</param>
        public void AddItemData(int itemID, int addAmount, InventoryBag_SO currentInventor)
        {
                //寻找同种物品
                while (addAmount > 0)
                {
                    int existingIndex = FindUnfilledItemIndex(itemID, currentInventor);
                    if (existingIndex == -1)
                        break;
                    InventoryItem targetItem = currentInventor.itemList[existingIndex];
                    int avaliableAmount = MaxItemStack - targetItem.itemAmount;
                    int minAmount = math.min(addAmount, avaliableAmount);
                    targetItem.itemAmount += minAmount;
                    currentInventor.itemList[existingIndex] = targetItem;
                    addAmount -= minAmount;

                }
                //寻找空位
                while (addAmount > 0)
                {
                    int emptyIndex = CheckBagCapacity(currentInventor);
                    if (emptyIndex == -1)
                    {
                        switch(currentInventor)
                        {
                            case InventoryBag_SO _ when currentInventor == playerBag:
                                EventHandel.CallPromptingInformation("背包已满，无法添加物品");
                                break;
                            case InventoryBag_SO _ when currentInventor == currentBox:
                                EventHandel.CallPromptingInformation("箱子已满，无法添加物品");
                                break;
                        }
                        break;
                    }
                    int newItemAmount = Math.Min(addAmount, MaxItemStack);
                    currentInventor.itemList[emptyIndex] = new InventoryItem
                    {
                        itemID = itemID,
                        itemAmount = newItemAmount
                    };
                    addAmount -= newItemAmount;
                }
                if(currentInventor == playerBag)
                {
                    CallBagData();
                }
#if UNITY_EDITOR
                EditorUtility.SetDirty(playerBag);
#endif
        }
        /// <summary>
        /// 查找第一个未满的同种物品堆
        /// </summary>
        /// <param name="itemID">物品ID</param>
        /// <param name="currentInventor">当前容器</param>
        private int FindUnfilledItemIndex(int itemID, InventoryBag_SO currentInventor)
        {
            for (int i = 0; i < currentInventor.itemList.Count; i++)
            {
                var item = currentInventor.itemList[i];
                if (item.itemID == itemID && item.itemAmount > 0 && item.itemAmount < MaxItemStack)
                {
                    return i;
                }
            }
            return -1;
        }
        /// <summary>
        /// 交换两个槽位
        /// </summary>
        /// <param name="fromIndex">起始槽位</param>
        /// <param name="formToIndex">目标槽位</param>
        /// <param name="slotType">槽位类型</param>
        public void SwitchSlot(int fromIndex, int formToIndex,SlotType slotType)
        {
            InventoryBag_SO currentInventor = slotType switch
            {
                SlotType.Bag => playerBag,
                SlotType.Box => currentBox,
                _ => null
            };
            if (currentInventor.itemList[fromIndex].itemID != 0)
            {
                var currentSlot = currentInventor.itemList[fromIndex];
                var targetSlot = currentInventor.itemList[formToIndex];
                if (targetSlot.itemID != 0)
                {
                    if (targetSlot.itemID == currentSlot.itemID)
                    {
                        if (targetSlot.itemAmount + currentSlot.itemAmount <= MaxItemStack)
                        {
                            var newSlot = new InventoryItem { itemID = currentSlot.itemID, itemAmount = currentSlot.itemAmount + targetSlot.itemAmount };
                            currentInventor.itemList[formToIndex] = newSlot;
                            currentInventor.itemList[fromIndex] = new InventoryItem();
                        }
                        else
                        {
                            var lestAmount = targetSlot.itemAmount + currentSlot.itemAmount - MaxItemStack;
                            currentInventor.itemList[formToIndex] = new InventoryItem { itemID = currentSlot.itemID, itemAmount = MaxItemStack };
                            currentInventor.itemList[fromIndex] = new InventoryItem { itemID = currentSlot.itemID, itemAmount = lestAmount };
                        }
                    }
                    else
                    {
                        currentInventor.itemList[fromIndex] = targetSlot;
                        currentInventor.itemList[formToIndex] = currentSlot;
                    }
                }
                else
                {
                    currentInventor.itemList[formToIndex] = currentSlot;
                    currentInventor.itemList[fromIndex] = new InventoryItem();
                }
                if(currentInventor == playerBag)
                {
#if UNITY_EDITOR
                    EditorUtility.SetDirty(playerBag);
#endif
                    EventHandel.CallUpDataInventoryUI(InventoryLocation.playerBag, playerBag.itemList);
                }
                else
                {
                EventHandel.CallUpDataInventoryUI(InventoryLocation.Box, currentInventor.itemList);
                }
            }
        }
        /// <summary>
        /// 跨容器交换或合并物品（例如背包与箱子）
        /// </summary>
        /// <param name="fromSlotType">来源容器类型</param>
        /// <param name="fromIndex">来源槽位索引</param>
        /// <param name="fromToSlotType">目标容器类型</param>
        /// <param name="fromToIndex">目标槽位索引</param>
        public void SwitchSlot(SlotType fromSlotType, int fromIndex, SlotType fromToSlotType, int fromToIndex)
        {
            InventoryBag_SO fromData = getDataType(fromSlotType);
            InventoryBag_SO fromToData = getDataType(fromToSlotType);
            InventoryItem fromSlot = fromData.itemList[fromIndex];
            InventoryItem fromToSlot = fromToData.itemList[fromToIndex];
            if (fromSlot.itemID != 0)
            {
                //目标槽位为空
                if (fromToSlot.itemID == 0)
                {
                    fromToData.itemList[fromToIndex] = new InventoryItem { itemID = fromSlot.itemID, itemAmount = fromSlot.itemAmount };
                    fromData.itemList[fromIndex] = new InventoryItem { };
                }
                //目标槽位有相同物品
                else if (fromToSlot.itemID == fromSlot.itemID)
                {
                    //相加后目标格子物品数量不超过上限，直接添加
                    if (fromToSlot.itemAmount + fromSlot.itemAmount <= MaxItemStack)
                    {
                        fromToData.itemList[fromToIndex] = new InventoryItem { itemID = fromSlot.itemID, itemAmount = fromSlot.itemAmount + fromToSlot.itemAmount };
                        fromData.itemList[fromIndex] = new InventoryItem { };
                    }
                    //目标槽位数量超过上限，无法完全合并，剩余物品直接添加进目标容器
                    else
                    {
                        fromToData.itemList[fromToIndex] = new InventoryItem { itemID = fromSlot.itemID, itemAmount = MaxItemStack };
                        AddItemData(fromSlot.itemID, fromSlot.itemAmount + fromToSlot.itemAmount - MaxItemStack, fromToData);
                        fromData.itemList[fromIndex] = new InventoryItem { };
                    }
                }
                //目标槽位有不同物品，直接交换
                else if (fromToSlot.itemID != 0)
                {
                    fromToData.itemList[fromToIndex] = fromSlot;
                    fromData.itemList[fromIndex] = fromToSlot;
                }
                EventHandel.CallUpDataInventoryUI(GetInventoryLocation(fromSlotType), fromData.itemList);
                EventHandel.CallUpDataInventoryUI(GetInventoryLocation(fromToSlotType), fromToData.itemList);
            }
        }

        /// <summary>
        /// 根据槽位类型获取对应的背包数据
        /// </summary>
        /// <param name="slotType">格子类型</param>
        /// <returns></returns>
        private InventoryBag_SO getDataType(SlotType slotType)
        {
            switch (slotType)
            {
                case SlotType.Bag:
                    return playerBag;
                case SlotType.Box:
                    return currentBox;
                default:
                    return null;
            }
        }
        /// <summary>
        /// 根据槽位类型获取对应的容器类型
        /// </summary>
        /// <param name="slotType">格子类型</param>
        /// <returns></returns>
        private InventoryLocation GetInventoryLocation(SlotType slotType)
        {
            switch (slotType)
            {
                case SlotType.Bag:
                    return InventoryLocation.playerBag;
                case SlotType.Box:
                    return InventoryLocation.Box;
                default:
                    return InventoryLocation.playerBag;
            }
        }
        /// <summary>
        /// 丢弃物品到场景
        /// </summary>
        /// <param name="pos">丢弃位置</param>
        /// <param name="ID">物品ID</param>
        /// <param name="itemType">物品类型</param>
        private void DropItemInScene(Vector3 pos, int ID, ItemType itemType)
        {
            RemoveItem(ID, 1, playerBag);
        }
        /// <summary>
        /// 获取当前选中的物品索引
        /// </summary>
        /// <param name="index">物品索引</param>
        private void GetItemIndex(int index)
        {
            currentIndex = index;
        }
        /// <summary>
        /// 移除目标背包中指定数量的物品
        /// </summary>
        /// <param name="ID">物品ID</param>
        /// <param name="removeAmount">移除数量</param>
        private void RemoveItem(int ID, int removeAmount,InventoryBag_SO currentInventor)
        {
            var index = currentIndex;
            if (currentInventor.itemList[index].itemAmount - removeAmount > 0)
            {
                var amount = currentInventor.itemList[index].itemAmount - removeAmount;
                var newItem = new InventoryItem { itemID = ID, itemAmount = amount };
                currentInventor.itemList[index] = newItem;
            }
            else if (currentInventor.itemList[index].itemAmount - removeAmount == 0)
            {
                var newItem = new InventoryItem { };
                currentInventor.itemList[index] = newItem;
            }
            else
            {
                return;
            }
            var location = currentInventor == playerBag ? InventoryLocation.playerBag : InventoryLocation.Box;
            EventHandel.CallUpDataInventoryUI(location, currentInventor.itemList);
            if (location != InventoryLocation.playerBag)
            EventHandel.CallUpDataInventoryUI(InventoryLocation.playerBag, playerBag.itemList);
            if(currentInventor == playerBag)
            {
                CallBagData();
            }
        }
        /// <summary>
        /// 查找容器中相同物品的总数量
        /// </summary>
        /// <param name="ID">物品ID</param>
        /// <param name="currentInventor">当前容器</param>
        public int SearchSameItemAmount(int ID, InventoryBag_SO currentInventor)
        {
            int amount = 0;
            foreach (var item in currentInventor.itemList)
            {
                if (item.itemID == ID)
                {
                    amount += item.itemAmount;
                }
            }
            return amount;
        }
        /// <summary>
        /// 从容器中移除指定数量的物品（优先移除堆叠数量较少的槽位）
        /// </summary>
        /// <param name="ID">物品ID</param>
        /// <param name="amount">移除数量</param>
        /// <param name="currentInventor">当前容器</param>
        private void RemoveItemFromTotalBag(int ID, int amount, InventoryBag_SO currentInventor)
        {
            int totalAmount = SearchSameItemAmount(ID, currentInventor);
            if (totalAmount >= amount)
            {
                for (int i = 0; i < currentInventor.itemList.Count; i++)
                {
                    var item = currentInventor.itemList[i];
                    if (item.itemID == ID)
                    {
                        if (item.itemAmount > amount)
                        {
                            currentInventor.itemList[i] = new InventoryItem { itemID = item.itemID, itemAmount = item.itemAmount - amount };
                            break;
                        }
                        else if (item.itemAmount == amount)
                        {
                            currentInventor.itemList[i] = new InventoryItem { };
                        }
                        else
                        {
                            amount -= item.itemAmount;
                            currentInventor.itemList[i] = new InventoryItem { };
                        }
                    }
                }
                if(currentInventor == playerBag)
                {
                    CallBagData();
                }
            }
            else
            {
                //物品数量不足，直接返回
                return;
            }
        }

        /// <summary>
        /// 记录拖拽物品的源槽位和目标槽位索引
        /// </summary>
        /// <param name="fromIndex">源槽位索引</param>
        /// <param name="targetIndex">目标槽位索引</param>
        public void GetIndex(int fromIndex, int targetIndex)
        {
            this.fromIndex = fromIndex;
            this.targetIndex = targetIndex;
        }
        #region 物品交易
        /// <summary>
        /// 交易物品（买入/卖出）
        /// </summary>
        /// <param name="amount">交易数量</param>
        /// <param name="itemDetails">物品信息</param>
        /// <param name="isSell">是否卖出（true卖出，false买入）</param>
        public void TradeItem(int amount, ItemDetails itemDetails, bool isSell)
        {
            if (isSell)      //卖出物品
            {
                int FromIndex = fromIndex;
                int Id = itemDetails.itemID;
                int itemAmount = playerBag.itemList[fromIndex].itemAmount;
                int BagAmonut = SearchSameItemAmount(Id, playerBag);
                if (BagAmonut >= amount)
                {
                    if (itemAmount >= amount)
                    {
                        playerBag.itemList[fromIndex] = new InventoryItem { itemID = Id, itemAmount = itemAmount - amount };
                    }
                    else
                    {
                        amount -= itemAmount;
                        playerBag.itemList[fromIndex] = new InventoryItem { };
                        RemoveItemFromTotalBag(Id, amount, playerBag);
                    }
                    playerCost += (int)(itemDetails.itemPrice * amount * itemDetails.sellPercentage);
                    EventHandel.CallUpDataInventoryUI(InventoryLocation.playerBag, playerBag.itemList);
                }
                else
                {
                    //提示物品数量不足
                    EventHandel.CallPromptingInformation("物品数量不足");
                }
            }
            else            //买入物品
            {
                int cost = itemDetails.itemPrice * amount;
                int TargetIndex = targetIndex;
                if (playerCost >= cost && playerBag.itemList[TargetIndex].itemID == 0)
                {
                    if (amount <= MaxItemStack)
                    {
                        playerBag.itemList[TargetIndex] = new InventoryItem { itemID = itemDetails.itemID, itemAmount = amount };
                    }
                    else if (CheckBagCapacity(playerBag) != -1)
                    {
                        playerBag.itemList[TargetIndex] = new InventoryItem { itemID = itemDetails.itemID, itemAmount = MaxItemStack };
                        AddItemData(itemDetails.itemID, amount - MaxItemStack, playerBag);
                    }
                    playerCost -= cost;
                    EventHandel.CallUpDataInventoryUI(InventoryLocation.playerBag, playerBag.itemList);
                }
                else
                {
                    //提示金钱不足或没有空位
                    EventHandel.CallPromptingInformation("金钱不足或没有空位");
                }
            }
        }
        #endregion
        #region 蓝图建造
        /// <summary>
        /// 检查是否拥有足够材料来建造蓝图物品
        /// </summary>
        /// <param name="BluePrintID">蓝图ID</param>
        /// <returns></returns>
        public bool CheckHaveEnoughAmount(int BluePrintID)
        {
            var BluePrint = BluePrintData.GetBluePrintFromID(BluePrintID);
            int enoughMaterial = 0;
            if (BluePrint != null)
            {
                for (int i = 0; i < BluePrint.materials.Length; i++)
                {
                    var material = BluePrint.materials[i];
                    if (SearchSameItemAmount(material.itemID, playerBag) >= material.itemAmount)
                    {
                        enoughMaterial++;
                    }
                    else
                    {
                        return false;
                    }
                }
                if (enoughMaterial == BluePrint.materials.Length)
                {
                    return true;
                }
            }
            return false;
        }
        #endregion
        #region 保存箱子及其数据
        /// <summary>
        /// 查找字典中是否含有该箱子
        /// </summary>
        /// <param name="key">箱子编号</param>
        /// <returns></returns>
        public List<InventoryItem> GetInventory(string key)
        {
            if (sceneBoxDict.ContainsKey(key))
            {
                return sceneBoxDict[key];
            }
            else
            {
                return null;
            }
        }
        /// <summary>
        /// 添加箱子到字典中
        /// </summary>
        /// <param name="box">地图中的箱子</param>
        public void AddBoxInDict(Box box)
        {
            string key = box.index + box.name;
            if (!sceneBoxDict.ContainsKey(key))
            {
                sceneBoxDict.Add(key, box.boxData.itemList);
            }
        }
        #endregion
        #region 给任务系统提供背包数据
        /// <summary>
        /// 接收任务，广播背包数据，供任务系统使用
        /// </summary>
        /// <param name="data"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void GetMission(MissionData data)
        {
            if(data.missionDetails.missionType == MissionType.collect|| data.missionDetails.missionType == MissionType.fight)
            {
                CallBagData();
            }
        }
        /// <summary>
        /// 广播背包数据，供任务系统使用
        /// </summary>
        private void CallBagData()
        {
            EventHandel.CallGetBagData(playerBag);
        }
        #endregion
        #region 数据存储
        public SaveData GenerateSaveData()
        {
            SaveData saveData = new SaveData();
            saveData.sceneInventoryDict.Add(playerBag.name, playerBag.itemList);
            foreach (var box in sceneBoxDict)
            {
                saveData.sceneInventoryDict.Add(box.Key, box.Value);
            }
            saveData.playerCont = playerCost;
            return saveData;
        }

        public void RestorData(SaveData saveData)
        {
            playerCost = saveData.playerCont;
            playerBag = Instantiate(playerBagTmplet);
            playerBag.itemList = saveData.sceneInventoryDict[playerBag.name];
            foreach (var item in saveData.sceneInventoryDict)
            {
                if (sceneBoxDict.ContainsKey(item.Key))
                {
                    sceneBoxDict[item.Key] = item.Value;
                }
            }
            EventHandel.CallUpDataInventoryUI(InventoryLocation.playerBag, playerBag.itemList);
        }
        #endregion 
    }
}