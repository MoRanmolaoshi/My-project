using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class CropItems
{
    public int seedItemID;
    [Header("种子不同阶段生长天数")]
    public int[] growthDays;
    public int totalGrowthDays
    {
        get
        {
            int days = 0;
            foreach (var amount in growthDays)
            {
                days += amount;
            }
            return days;
        }
    }
    [Header("不同生长阶段的Prefab")]
    public GameObject[] growthPrefabs;
    [Header("不同生长阶段的图片")]
    public Sprite[] growthSprite;
    [Header("可种植季节")]
    public Season[] growthSeasons;

    [Space]
    [Header("可收割工具")]
    public int[] havestToolItemID;
    [Header("收割次数")]
    public int[] havestCounts;
    [Header("收割后转换成的物品")]
    public int transferItemID;

    [Space]
    [Header("收割后的果实信息")]
    public int[] producedItemID;
    public int[] minAmount;
    public int[] maxAmount;
    public Vector2 spawnRadius;
    [Header("再次生长时间")]
    public int reGrowDays;
    public int reGrowTimes;
    [Space]
    [Header("Options")]
    public bool generateAtPlayer;
    public bool hasAnimation;
    public bool hasParticalEffect;
    [Header("音效/特效")]
    public ParticaleEffect particaleEffect;
    public Vector3 effectPos;
    public SoundName soundName;
    /// <summary>
    /// 判断当前工具是否可用
    /// </summary>
    /// <param name="itemDetails">当前工具信息</param>
    /// <returns></returns>
    public bool CheckToolAveliable(ItemDetails itemDetails)
    {
        foreach (var tool in havestToolItemID)
        {
            if (tool == itemDetails.itemID)
            {
                return true;
            }
            
        }
        return false;
    }
    /// <summary>
    /// 返回对应工具使用次数
    /// </summary>
    /// <param name="toolID">工具ID</param>
    /// <returns></returns>
    public int GetTotalRequaireCount(int toolID)
    {
        for (int i = 0; i < havestToolItemID.Length; i++)
        {
            if (toolID == havestToolItemID[i])
            {
                return havestCounts[i];
            }
        }
        return -1;
    }
}
