using UnityEngine;

/// <summary>
/// 任务需求基类 — 不同任务类型的需求都继承自此类
/// </summary>
[System.Serializable]
public abstract class MissionBaseRequireMent
{
    [Tooltip("当前进度数量")]
    public int currentAmount;

    /// <summary>
    /// 判断任务需求是否完成
    /// </summary>
    public abstract bool IsCompleted();
}

/// <summary>
/// 采集任务需求
/// </summary>
[System.Serializable]
public class CollectMissionRequirement : MissionBaseRequireMent
{
    [Tooltip("需要收集的物品ID")]
    public int requiredItemID;
    [Tooltip("需要收集的数量")]
    public int requiredAmount;

    public override bool IsCompleted()
    {
        return currentAmount >= requiredAmount;
    }
}

/// <summary>
/// 战斗任务需求
/// </summary>
[System.Serializable]
public class AttackMissionRequirement : MissionBaseRequireMent
{
    [Tooltip("需要击败的敌人ID")]
    public int requiredEnemyID;
    [Tooltip("需要击败的数量")]
    public int requiredAmount;

    public override bool IsCompleted()
    {
        return currentAmount >= requiredAmount;
    }
}

/// <summary>
/// 探索任务需求
/// </summary>
[System.Serializable]
public class ExploreMissionRequirement : MissionBaseRequireMent
{
    [Tooltip("需要到达的场景名称")]
    public string requiredSceneName;

    public override bool IsCompleted()
    {
        return currentAmount >= 1;
    }
}

/// <summary>
/// 对话任务需求
/// </summary>
[System.Serializable]
public class TalkMissionRequirement : MissionBaseRequireMent
{
    [Tooltip("需要对话的NPC 名字")]
    public string requiredNPCName;

    public override bool IsCompleted()
    {
        return currentAmount >= 1;
    }
}
