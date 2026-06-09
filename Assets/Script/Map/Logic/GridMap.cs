using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

[ExecuteInEditMode]
public class GridMap : MonoBehaviour
{
    public MapData_SO mapData;
    public GridType gridType;
    public Tilemap currentTileMap;
    private void OnEnable()
    {
        if (!Application.IsPlaying(this))
        {
            currentTileMap = GetComponent<Tilemap>();

            if (mapData != null)
                mapData.tileProperty.Clear();
        }
    }
    private void OnDisable()
    {
        if (!Application.IsPlaying(this))
        {
            currentTileMap = GetComponent<Tilemap>();
        }
#if UNITY_EDITOR
        UpdateTileProperty();
        if (mapData != null)
            EditorUtility.SetDirty(mapData);
#endif
    }
    /// <summary>
    /// 获取场景中对应Tile的数据
    /// </summary>
    private void UpdateTileProperty()
    {
        currentTileMap.CompressBounds();
        if (!Application.IsPlaying(this))
        {
            if (mapData != null)
            {
                Vector3Int startPoint = currentTileMap.cellBounds.min;
                Vector3Int endPoint = currentTileMap.cellBounds.max;
                for (int x = startPoint.x; x < endPoint.x; x++)
                {
                    for (int y = startPoint.y; y < endPoint.y; y++)
                    {
                        TileBase tile = currentTileMap.GetTile(new Vector3Int(x, y, 0));
                        if (tile != null)
                        {
                            TileProperty newTile = new TileProperty
                            {
                                tileCoordinate = new Vector2Int(x, y),
                                gridType = this.gridType,
                                booltypevalue = true,
                            };
                            mapData.tileProperty.Add(newTile);
                        }
                    }
                }
            }
        }
    }
}
