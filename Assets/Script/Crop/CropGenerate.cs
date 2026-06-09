using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Mor.Map;
using System;
namespace Mor.Crop
{
    public class CropGenerate : MonoBehaviour
    {
        public int SeedID;
        public int SeedGrowthDays;
        private Grid currentGrid;

        private void Awake()
        {
            currentGrid = FindObjectOfType<Grid>();
            //GenerateCrop();
        }
        private void OnEnable()
        {
            EventHandel.GenerateObjAtStart += GenerateCrop;
        }
        private void OnDisable()
        {
            EventHandel.GenerateObjAtStart -= GenerateCrop;
        }
        private void GenerateCrop()
        {
            Vector3Int gridPos = currentGrid.WorldToCell(transform.position);
            TileItems tile = MapManager.Instance.GetTileItemsFromMousePos(gridPos);
            if (tile == null)
            {
                tile = new TileItems();
                tile.tilex = gridPos.x;
                tile.tiley = gridPos.y;
            }
            tile.DaySinceWater = -1;
            tile.SeedID = this.SeedID;
            tile.DaySeedUP = SeedGrowthDays;
            MapManager.Instance.UpdateTileDetails(tile);
        }
    }
}

