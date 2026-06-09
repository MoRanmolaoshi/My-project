using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace Mor.mission
{
    public class MissionSlotControl : MonoBehaviour
    {
        [Header("任务数据")]
        public MissionData missionData;
        [Header("UI组件")]
        public Text missionNameText;
        public Text missionInformationText;
        public Image missiontype;
        public Image missionState;
        [Header("任务图标")]
        public List<Sprite> missionTypeIcons;
        public List<Sprite> missionStateIcons;
        [Header("任务状态")]
        public MissionState currentMissionState;
        public MissionType currentMissionType;
        /// <summary>
        /// UI更新
        /// </summary>
        public void UpdateMissionSlot()
        {
            if (missionData != null)
            {
                if(missionData.missionDetails.missionState != MissionState.notStart)
                {
                    missionNameText.text = missionData.missionDetails.missionName;
                    missionInformationText.text = missionData.missionDetails.missionInformation;
                    currentMissionState = missionData.missionDetails.missionState;
                    currentMissionType = missionData.missionDetails.missionType;
                    missiontype.sprite = missionTypeIcons[(int)currentMissionType];
                    missionState.sprite = missionStateIcons[(int)currentMissionState];
                }
            }
        }
    }
}
