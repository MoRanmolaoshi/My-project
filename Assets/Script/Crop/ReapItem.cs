using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Mor.Crop 
{
    public class ReapItem : MonoBehaviour
    {
        private CropItems cropItems;
        private Transform playerTransform => FindObjectOfType<Player>().transform;

        public void InitCropData(int Id)
        {
            cropItems = CropManager.Instance.GetCropItems(Id);
        }

        /// <summary>
        /// 作物收获到背包/地面生成
        /// </summary> 
        public void SpwanHarvestAmount()
        {
            for (int i = 0; i < cropItems.producedItemID.Length; i++)
            {
                int harvestAmount;
                if (cropItems.minAmount[i] == cropItems.maxAmount[i])
                {
                    harvestAmount = cropItems.minAmount[i];
                }
                else
                {
                    harvestAmount = Random.Range(cropItems.minAmount[i], cropItems.maxAmount[i] + 1);
                }
                if (cropItems.generateAtPlayer)
                {
                    for (int j = 0; j < harvestAmount; j++)
                    {
                        EventHandel.CallHarvestAtPlayerPosition(cropItems.producedItemID[i]);
                    }
                }
                else
                {
                    for (int j = 0; j < harvestAmount; j++)
                    {
                        //在地面范围内随机生成
                        var dirX = transform.position.x > playerTransform.position.x ? 1 : -1;
                        var pos = new Vector3(transform.position.x + Random.Range(dirX, dirX * cropItems.spawnRadius.x), transform.position.y + Random.Range(-cropItems.spawnRadius.y, cropItems.spawnRadius.y), 0);
                        EventHandel.CallInstantiateItemInScene(pos, cropItems.producedItemID[i]);
                    }
                }
            }
        }
    }
}


