using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Mor.dialogue
{
    [System.Serializable]
    public class DialogueData
    {
        public MissionData missionData;
        public Sprite headImage;
        public string charecterName;
        [TextArea]
        public string dialogueInformation;
        public bool onLeft;
        public bool hasToPause;
        public bool isDone;
        [Header("对话播放条件")]
        public MissionData requiredMission;
        public MissionState requiredMissionState;
        public bool onlyOnce;
        [Header("关闭SO")]
        public bool closeSOAfterPlayed;
        public DialogueDataSO nextSOAfterPlayer;
    }
}
