using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;

public class CropBase : MonoBehaviour
{
    public CropItems cropItems;
    private int harvestActionCount;
    public TileItems currentTile;
    private Animator animator;
    public bool canHarvest => currentTile.DaySeedUP >= cropItems.totalGrowthDays;
    private Transform playerTransform => FindObjectOfType<Player>().transform;
    public void ProcessToolAction(ItemDetails toolItem,TileItems tile)
    {
        if (tile == null)
            return;
        currentTile = tile;
        int requireActionCount = cropItems.GetTotalRequaireCount(toolItem.itemID);
        animator = GetComponentInChildren<Animator>();

        if (requireActionCount == -1)
        {
            return;
        }
        //计数器增加
        if (harvestActionCount < requireActionCount)
        {
            harvestActionCount++;
            //动画播放
            if (animator != null && cropItems.hasAnimation)
            {
                if (playerTransform.position.x < transform.position.x)
                {
                    animator.SetTrigger("RotateRight");
                }
                else
                {
                    animator.SetTrigger("RotateLeft");
                }
            }
            //粒子效果播放
            if (cropItems.hasParticalEffect)
            {
                EventHandel.CallParticleEffectEven(cropItems.particaleEffect, transform.position + cropItems.effectPos);
            }
            if(cropItems.soundName != SoundName.none)
            {
                AudioDetails audioDetails = AudioManager.Instance.AudioDataSO.GetAudioDetails(cropItems.soundName,Weathers.sun);
                EventHandel.CallStartEffectAudio(audioDetails);
            }

        }
        if (harvestActionCount >= requireActionCount)
        {
            if (cropItems.generateAtPlayer || !cropItems.hasAnimation)
            {
                //收获作物
                SpwanHarvestAmount();
            }
            if (cropItems.hasAnimation)
            {
                //物品被破坏效果
                if (playerTransform.transform.position.x < transform.position.x)
                {
                    animator.SetTrigger("FallingRight");
                }
                else
                {
                    animator.SetTrigger("FallingLeft");
                }
                StartCoroutine(HarvestAfterAnimtor());
                EventHandel.CallGetAudioDetailsBbySoundName(cropItems.soundName);
            }
        }
    }
    /// <summary>
    /// 动画播放完成后生成物品
    /// </summary>
    /// <returns></returns>
    private IEnumerator HarvestAfterAnimtor()
    {
        while(!animator.GetCurrentAnimatorStateInfo(0).IsName("End"))
        {
            yield return null;
        }
        //执行物品生成
        SpwanHarvestAmount();
        if(cropItems.transferItemID != 0)
        {
            CreatTransforItem();
        }
    }
    private void CreatTransforItem()
    {
        currentTile.SeedID = cropItems.transferItemID;
        currentTile.DaySeedUP = 0;
        currentTile.DaySinceLastHarvest = -1;
        EventHandel.CallRefashCurrentMap();
    }
    /// <summary>
    /// 作物收获到背包/地面生成
    /// </summary>
    private void SpwanHarvestAmount()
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
        if (currentTile != null)
        {
            currentTile.DaySinceLastHarvest++;
            if (cropItems.reGrowTimes > currentTile.DaySinceLastHarvest && cropItems.reGrowDays > 0)
            {
                currentTile.DaySeedUP = cropItems.totalGrowthDays - cropItems.reGrowDays;
                EventHandel.CallRefashCurrentMap();
            }
            else
            {
                currentTile.SeedID = -1;
                currentTile.DaySinceLastHarvest = -1;
            }
            Destroy(gameObject);
        }
    }

}
