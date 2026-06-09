using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Map/MapData")]
public class MapData_SO : ScriptableObject
{
    [SceneName] public string sceneName;
    [Header("地图信息")]
    public int gridHeight;
    public int gridWidth;
    [Header("地图左下角原点信息")]
    public int originX;
    public int originY;
    public List<TileProperty> tileProperty;
}
