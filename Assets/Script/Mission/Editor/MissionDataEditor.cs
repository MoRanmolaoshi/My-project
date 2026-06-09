using UnityEditor;
using UnityEngine;

/// <summary>
/// MissionData 的自定义 Inspector — 根据 MissionType 自动切换 MissionBaseRequireMent 子类型
/// </summary>
[CustomEditor(typeof(MissionData))]
public class MissionDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        MissionData data = (MissionData)target;
        MissionDetails details = data.missionDetails;

        if (details == null)
        {
            DrawDefaultInspector();
            return;
        }

        // 1. 检查当前 requirement 是否需要切换
        System.Type expectedType = GetRequirementType(details.missionType);
        MissionBaseRequireMent currentReq = details.missionRequirements;

        bool needSwitch = currentReq == null || currentReq.GetType() != expectedType;

        if (needSwitch)
        {
            // 保存旧的 currentAmount（进度保留，不丢失）
            int previousAmount = currentReq?.currentAmount ?? 0;

            // 创建新的 requirement
            details.missionRequirements = CreateRequirement(details.missionType);
            details.missionRequirements.currentAmount = previousAmount;

            EditorUtility.SetDirty(data);
        }

        // 2. 绘制 Inspector
        serializedObject.Update();
        DrawDefaultInspector();
        serializedObject.ApplyModifiedProperties();
    }

    /// <summary>
    /// 根据任务类型返回对应的 Requirement 子类
    /// </summary>
    private System.Type GetRequirementType(MissionType type)
    {
        return type switch
        {
            MissionType.collect     => typeof(CollectMissionRequirement),
            MissionType.fight       => typeof(AttackMissionRequirement),
            MissionType.exploration => typeof(ExploreMissionRequirement),
            MissionType.talk        => typeof(TalkMissionRequirement),
            _ => null
        };
    }

    /// <summary>
    /// 创建对应类型的 Requirement 实例
    /// </summary>
    private MissionBaseRequireMent CreateRequirement(MissionType type)
    {
        return type switch
        {
            MissionType.collect     => new CollectMissionRequirement(),
            MissionType.fight       => new AttackMissionRequirement(),
            MissionType.exploration => new ExploreMissionRequirement(),
            MissionType.talk        => new TalkMissionRequirement(),
            _ => null
        };
    }
}
