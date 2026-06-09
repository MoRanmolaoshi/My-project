using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mor.Inventory;
using Mor.Tranform;
namespace Mor.mission
{
    public class MissionManager : Singleton<MissionManager>
    {
        [Header("UI组件")]
        public MissionUI missionUI;
        [Header("任务数据")]
        private Dictionary<string, MissionData> missionDataDictionary = new Dictionary<string, MissionData>();
        private MissionData currentMissionData;
        [Header("背包数据")]
        private InventoryBag_SO playerBagData;
        private void OnEnable()
        {
            EventHandel.MissionDataEvent += OnReceiveMissionData;
            EventHandel.GetBagData += OnGetBagData;
            EventHandel.DialogueNumber += TalkMission;
            EventHandel.SceneChange += ExploreMission;
        }

        private void OnDisable()
        {
            EventHandel.MissionDataEvent -= OnReceiveMissionData;
            EventHandel.GetBagData -= OnGetBagData;
            EventHandel.DialogueNumber -= TalkMission;
            EventHandel.SceneChange -= ExploreMission;
        }

       
        /// <summary>
        /// 接收来自对话系统广播的 MissionData，更新任务数据字典，并根据任务状态处理不同的任务逻辑
        /// </summary>
        /// <param name="missionData"></param>
        private void OnReceiveMissionData(MissionData missionData)
        {
           
            // 任务接取：notStart → inProgress
            if (missionData.missionDetails.missionState == MissionState.notStart)
            {
                missionData.missionDetails.missionState = MissionState.inProgress;
            }
            currentMissionData = missionData;
            UpDateMissionDict(missionData);
            Debug.Log(missionDataDictionary.Count);
            switch(missionData.missionDetails.missionType)
            {
                case MissionType.collect:
                    OnGetBagData(Inventorymanager.Instance.playerBag);   //检查收集任务是否已经完成
                    break;
                case MissionType.talk:
                    TalkMission(null,1);
                    break;
                case MissionType.exploration:
                    ExploreMission(null,Vector3.zero);
                    break;
            }
        }
        /// <summary>
        /// 收集任务实现逻辑：
        /// 在背包打开/增加物品/减少物品/接收任务时接收背包数据，检查进行中的收集任务是否完成，并更新任务状态
        /// </summary>
        /// <param name="bagData">背包数据</param>
        private void OnGetBagData(InventoryBag_SO bagData)
        {
            playerBagData = bagData;
            // 创建快照后再遍历，防止 GetReward → UpDateMissionDict 修改字典导致枚举异常
            var missionsSnapshot = new List<MissionData>(missionDataDictionary.Values);
            foreach (var missionData in missionsSnapshot)
            {
                var details = missionData.missionDetails;

                // 只处理进行中的收集类型任务
                if (details.missionType != MissionType.collect) continue;
                if (details.missionState != MissionState.inProgress) continue;

                if (details.missionRequirements is CollectMissionRequirement requirement)
                {
                    // 在背包中查找对应物品的数量
                    requirement.currentAmount = 0;
                    foreach (var item in playerBagData.itemList)
                    {
                        if (item.itemID == requirement.requiredItemID)
                        {
                            requirement.currentAmount += item.itemAmount;
                        }
                    }
                    // 判断是否满足目标数量，完成任务
                    if (requirement.IsCompleted())
                    {
                        GetReward(missionData);
                    }
                }
            }
        }
        /// <summary>
        /// 对话类型任务处理
        /// </summary>
        private void TalkMission(string name,int number)
        {
            // 创建快照后再遍历，防止 GetReward → UpDateMissionDict 修改字典导致枚举异常
            var missionsSnapshot = new List<MissionData>(missionDataDictionary.Values);
            foreach (var missionData in missionsSnapshot)
            {
                var details = missionData.missionDetails;

                // 只处理进行中的对话类型任务
                if (details.missionType != MissionType.talk) continue;
                if (details.missionState != MissionState.inProgress) continue;

                if (details.missionRequirements is TalkMissionRequirement requirement)
                {
                    if(NPCManager.Instance.NpcDialogueCount.ContainsKey(requirement.requiredNPCName))
                    {
                        requirement.currentAmount = NPCManager.Instance.NpcDialogueCount[requirement.requiredNPCName];
                        if(requirement.IsCompleted())
                        {
                            GetReward(missionData);
                        }
                    }
                }
            }
        }
        /// <summary>
        /// 探索类型任务处理
        /// </summary>
        /// <param name="sceneToGo">去到的场景名</param>
        /// <param name="vector"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void ExploreMission(string sceneToGo, Vector3 vector)
        {
            // 创建快照后再遍历，防止 GetReward → UpDateMissionDict 修改字典导致枚举异常
            var missionsSnapshot = new List<MissionData>(missionDataDictionary.Values);
            foreach (var missionData in missionsSnapshot)
            {
                var details = missionData.missionDetails;

                // 只处理进行中的探索类型任务
                if (details.missionType != MissionType.exploration) continue;
                if (details.missionState != MissionState.inProgress) continue;

                if (details.missionRequirements is ExploreMissionRequirement requirement)
                {
                    // 优先使用事件参数判断（不依赖 TransformManager 的订阅顺序）
                    if (!string.IsNullOrEmpty(sceneToGo) && sceneToGo == requirement.requiredSceneName)
                    {
                        requirement.currentAmount = 1;
                        GetReward(missionData);
                        continue;
                    }

                    // 通过 TransformManager 的频率字典判断（用于接取任务时的初始检查）
                    if (TransformManager.Instance.sceneArriveFrequency.ContainsKey(requirement.requiredSceneName))
                    {
                        requirement.currentAmount = TransformManager.Instance.sceneArriveFrequency[requirement.requiredSceneName];
                        if (requirement.IsCompleted())
                        {
                            GetReward(missionData);
                        }
                    }
                }
            }
        }
        /// <summary>
        /// 更新任务数据字典中的任务数据
        /// </summary>
        /// <param name="missionData">任务数据</param>
        private void UpDateMissionDict(MissionData missionData)
        {
            var currentMissionDetails = missionData.missionDetails;
            if(missionDataDictionary.ContainsKey(currentMissionDetails.missionName + currentMissionDetails.missionType.ToString()))
            {
                missionDataDictionary[currentMissionDetails.missionName + currentMissionDetails.missionType.ToString()] = missionData;
            }
            else
            {
                missionDataDictionary.Add(currentMissionDetails.missionName + currentMissionDetails.missionType.ToString(), missionData);
            }
            if (missionUI != null)
                missionUI.UpDateMissionUI(missionDataDictionary);
        }
        /// <summary>
        /// 发放任务奖励，更新任务状态为已完成，并刷新UI显示
        /// </summary>
        /// <param name="missionData"></param>
        private void GetReward(MissionData missionData)
        {
            //发放奖励
            int rewardID = missionData.missionDetails.GetItemID;
            int rewardAmount = missionData.missionDetails.GetItemAmount;
            int rewardGold = missionData.missionDetails.GoldReward;
            missionData.missionDetails.missionState = MissionState.completed;
            UpDateMissionDict(missionData);
            if(rewardID != 0 && rewardAmount != 0)
            {
                Inventorymanager.Instance.AddItemData(rewardID, rewardAmount, Inventorymanager.Instance.playerBag);
            }
            if(rewardGold != 0)
            {
                Inventorymanager.Instance.playerCost += rewardGold;
            }
        }
        
    }
}
