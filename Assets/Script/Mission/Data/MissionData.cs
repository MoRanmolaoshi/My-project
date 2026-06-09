using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "MissionDatas/MissionData")]
public class MissionData : ScriptableObject
{
    public MissionDetails missionDetails;
}
/// <summary>
/// 任务详情,包含任务名称,任务描述,任务类型,任务状态,奖励等信息
/// </summary>
[System.Serializable]
public class MissionDetails
{
    public string missionName;
    [TextArea(3,5)]
    public string missionInformation;
    public MissionType missionType;
    public MissionState missionState;
    public int GoldReward;
    public int GetItemID;
    public int GetItemAmount;
    [SerializeReference]
    public MissionBaseRequireMent missionRequirements;
}
