using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Setting
{
    public const float itemFadeDuration = 0.5f;
    public const float targetColor = 0.5f;

    //游戏时间阈值
    public const float secondFlow = 0.12f;//数值越小，速度越快
    public const int secondMax = 59;
    public const int minuteMax = 59;
    public const int hourMax = 23;
    public const int dayMax = 29;
    //加载时场景遮罩
    public const float fadeDuration = 1.5f;

    //网格大小
    public const float gridCellSize = 1f;
    public const float gridCellDiagonalSize = 1.4f;
    public const float pixelSize = 0.01f;   //20*20对应1像素
    public const int gridMaxSize = 9999;
    //计时器
    public const float breakTime = 5f;      //NPC待机动画播放间隔
    //灯光
    public static TimeSpan moring = new TimeSpan(5, 0, 0);
    public static TimeSpan night = new TimeSpan(8, 0, 0);
    public const float changeDuration = 25f;
    //玩家初始位置
    public static Vector3 startPos = new Vector3(23, -3, 0);
    //玩家初始金钱
    public const int startCoin = 10000;
}
