using Mor.Inventory;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
namespace Mor.Crop
{
    public class CropManager : Singleton<CropManager>
    {
        public CropData_SO cropDataSO;
        private Transform cropParent;
        private Grid currentGrid;
        private Season currentSeason;
        private void OnEnable()
        {
            EventHandel.PlantSeedEvent += PlantSeedEvent;
            EventHandel.AfterSceneLoad += AfterSceneLoad;
            EventHandel.HSInformation += HSInformation;
        }
        private void OnDisable()
        {
            EventHandel.PlantSeedEvent -= PlantSeedEvent;
            EventHandel.AfterSceneLoad -= AfterSceneLoad;
            EventHandel.HSInformation -= HSInformation;
        }
        private void PlantSeedEvent(int id, TileItems tileItems)
        {
            CropItems currentCrop = GetCropItems(id);
            if (currentCrop != null && tileItems.SeedID == -1 && SeasonAvaliable(currentCrop)) //用于第一次种植
            {
                tileItems.SeedID = currentCrop.seedItemID;
                tileItems.DaySeedUP = 0;
                //显示作物
                DisPlayCropPlant(currentCrop, tileItems);
            }
            else if (tileItems.SeedID != -1) //刷新场景
            {
                //显示作物
                DisPlayCropPlant(currentCrop, tileItems);
            }
        }
        /// <summary>
        /// 显示农作物到地图中
        /// </summary>
        /// <param name="cropItems">农作物信息</param>
        /// <param name="tileItems">瓦片信息</param>
        private void DisPlayCropPlant(CropItems cropItems,TileItems tileItems)
        {
            int cropStages = cropItems.growthDays.Length;
            int currentStage = 0;
            int dayCounter = cropItems.totalGrowthDays;
            for (int i = cropStages - 1; i >= 0; i--)
            {
                if (tileItems.DaySeedUP >= dayCounter)
                {
                    currentStage = i;
                    break;
                }
                else
                {
                    dayCounter -= cropItems.growthDays[i];
                }
            }
            GameObject currentPrefab = cropItems.growthPrefabs[currentStage];
            Sprite currentSprite = cropItems.growthSprite[currentStage];
            Vector3 pos = new Vector3(tileItems.tilex + 0.5f, tileItems.tiley + 0.5f, 0);
            GameObject crop = Instantiate(currentPrefab, pos, Quaternion.identity, cropParent);
            crop.GetComponentInChildren<SpriteRenderer>().sprite = currentSprite;
            crop.GetComponent<CropBase>().cropItems = cropItems;
            crop.GetComponent<CropBase>().currentTile = tileItems;
            //Debug.Log(cropItems.seedItemID);
            //Debug.Log(tileItems.SeedID);
        }
        private void AfterSceneLoad()
        {
            currentGrid = FindObjectOfType<Grid>();
            cropParent = GameObject.FindGameObjectWithTag("Crop Parent").GetComponent<Transform>();
        }
        private void HSInformation(int day, Season season)
        {
            currentSeason = season;
        }
        /// <summary>
        /// 通过种子ID获取种子的信息
        /// </summary>
        /// <param name="id">种子ID</param>
        /// <returns></returns>
        public CropItems GetCropItems(int id)
        {
            return cropDataSO.cropItems.Find(c => c.seedItemID == id);
        }
        /// <summary>
        /// 判断当前季节是否可以种植
        /// </summary>
        /// <param name="cropItems">种子的信息</param>
        /// <returns></returns>
        private bool SeasonAvaliable(CropItems cropItems)
        {
            foreach (Season cropSeason in cropItems.growthSeasons)
            {
                if (currentSeason == cropSeason)
                {
                    return true;
                }
            }
            return false;
        }
    }
}

