using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace Mor.mission
{
    public class MissionUI : MonoBehaviour
    {
        [Header("UI组件")]
        public GameObject missionUIPanel;
        public GameObject slotPrefab;
        public GameObject missionList;
        [Header("任务槽位")]
        public List<MissionSlotControl> missionSlots = new List<MissionSlotControl>();
        private InputSystem inputSystem;

        private void Awake()
        {
            inputSystem = new InputSystem();
        }

        private void Start()
        {
            missionSlots = GetComponentsInChildren<MissionSlotControl>(true).ToList();
            missionUIPanel.SetActive(false);
        }
        

        private void OnEnable()
        {
            inputSystem.UI.Mission.started += ToggleMissionUI;
            inputSystem.Enable();
        }

        private void OnDisable()
        {
            inputSystem.UI.Mission.started -= ToggleMissionUI;
            inputSystem.Disable();
        }
        private void ToggleMissionUI(UnityEngine.InputSystem.InputAction.CallbackContext context)
        {
            bool isActive = missionUIPanel.activeSelf;
            missionUIPanel.SetActive(!isActive);
        }
        /// <summary>
        /// 根据任务字典更新任务UI：清空现有槽位，按字典数量实例化slotPrefab，并按顺序赋值missionData
        /// </summary>
        /// <param name="missionDict">任务数据字典</param>
        public void UpDateMissionUI(Dictionary<string, MissionData> missionDict)
        {
            // 1. 清除现有的任务槽位
            foreach (var slot in missionSlots)
            {
                if (slot != null && slot.gameObject != null)
                {
                    Destroy(slot.gameObject);
                }
            }
            missionSlots.Clear();

            // 2. 如果字典为空则直接返回
            if (missionDict == null || missionDict.Count == 0)
                return;

            // 3. 按Key排序，保证UI显示顺序一致
            var sortedMissions = new List<MissionData>(missionDict.Values);
            sortedMissions.Sort((a, b) =>
                string.Compare(
                    a.missionDetails.missionName + a.missionDetails.missionType,
                    b.missionDetails.missionName + b.missionDetails.missionType,
                    System.StringComparison.Ordinal));

            // 4. 按顺序实例化slotPrefab并赋值missionData
            foreach (var missionData in sortedMissions)
            {
                // 跳过未开始的任务
                if (missionData.missionDetails.missionState == MissionState.notStart)
                    continue;

                GameObject newSlot = Instantiate(slotPrefab, missionList.transform);
                MissionSlotControl slotControl = newSlot.GetComponent<MissionSlotControl>();
                if (slotControl != null)
                {
                    slotControl.missionData = missionData;
                    slotControl.UpdateMissionSlot();
                    missionSlots.Add(slotControl);
                }
            }
        }
    }
}