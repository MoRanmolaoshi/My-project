using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
[System.Serializable]
public class ItemDetails
{
    public int itemID;
    public string itemName;
    public ItemType itemType;
    public UnityEngine.Sprite itemIcon;
    public Sprite itemOnWorldSprite;
    public String itemInfomation;
    public float itemUseRadius;
    public bool canPickedUp;
    public bool canDropped;
    public bool canCarried;
    public int itemPrice;
    [Range(0,1)]
    public float sellPercentage;
}
/// <summary>
/// 背包信息
/// </summary>
[System.Serializable]
public struct InventoryItem
{
    public int itemID;
    public int itemAmount;
}
/// <summary>
/// 动画信息
/// </summary>
[System.Serializable]
public class AnimatorType
{
    public HoldType holdTypes;
    public BodyType bodyTypes;
    public AnimatorOverrideController overrideController;
}
/// <summary>
/// 物品坐标信息
/// </summary>
[System.Serializable]
public class SerializableVector3
{
    public float x, y, z;
    public SerializableVector3(Vector3 position)
    {
        this.x = position.x;
        this.y = position.y;
        this.z = position.z;
    }
    public Vector3 ToVector3()
    {
        return new Vector3(x, y, z);
    }
    public Vector3Int ToVector3Int()
    {
        return new Vector3Int((int)x, (int)y, (int)z);
    }

    public Vector2Int ToVector2()
    {
        return new Vector2Int((int)x, (int)y);
    }
}
/// <summary>
/// 场景物品信息
/// </summary>
[System.Serializable]
public class SceneItem
{
    public int ID;
    public SerializableVector3 position;
}
//场景地图信息
[System.Serializable]
public class TileProperty
{
    public Vector2Int tileCoordinate;
    public GridType gridType;
    public bool booltypevalue;
}
//瓦片数据
[System.Serializable]
public class TileItems
{
    public int tilex, tiley;
    public bool canDig;
    public bool canDrop;
    public bool canPlaceFurniture;
    public bool canNPCObstance;
    public int DaySinceDig = -1;
    public int DaySinceWater = -1;
    public int DaySeedUP = -1;
    public int SeedID = -1;
    public int DaySinceLastHarvest = -1;
}
[System.Serializable]
public class NPCItems
{
    public Transform NPC;
    public string startScene;
    public Vector3 startPos;
}

//NPC跨场景移路径
[Serializable]
public class SceneChangePath
{
    public string startScene;
    public string endScene;
    public List<NPCScenePath> npcScenePaths;
}
[Serializable]
public class NPCScenePath
{
    public string sceneName;
    public Vector2Int startGridPos;
    public Vector2Int endGridPos;
}
//场景家具信息
[Serializable]
public class SceneFurniture
{
    public int furID;
    public SerializableVector3 furPos;
    public int boxIndex;
}

