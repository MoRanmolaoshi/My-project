using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Mor.Inventory;

public class AnimatorOverride : MonoBehaviour
{
    private Animator[] animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    public List<AnimatorType> animatorTypes;
    private Dictionary<string, Animator> animatorDictionary = new Dictionary<string, Animator>();
    private void Awake()
    {
        animator = GetComponentsInChildren<Animator>();
        spriteRenderer.enabled = false;
        foreach (var anim in animator)
        {
            animatorDictionary.Add(anim.name, anim);
        }
    }
    private void OnEnable()
    {
        EventHandel.OnSelectSlot += SelectSlot;
        EventHandel.BeforeSceneUnLoad += BeforeSceneUnLoad;
        EventHandel.HarvestAtPlayerPosition += HarvestAtPlayerPosition;
    }
    private void OnDisable()
    {
        EventHandel.OnSelectSlot -= SelectSlot;
        EventHandel.BeforeSceneUnLoad -= BeforeSceneUnLoad;
        EventHandel.HarvestAtPlayerPosition -= HarvestAtPlayerPosition;
    }
    private void SelectSlot(ItemDetails itemDetails, bool isSelect)
    {
        if (itemDetails == null)
            { return; }
        //根据当前物品种类切换对应动画
        HoldType nowType = itemDetails.itemType switch
        {
            ItemType.Seed => HoldType.Carry,
            ItemType.Commodity => HoldType.Carry,
            ItemType.HoeTool =>HoldType.Hoe,
            ItemType.WaterTool =>HoldType.Water,
            ItemType.CollectTool => HoldType.Collect,
            ItemType.ChopTool => HoldType.Chop,
            ItemType.BreakTool => HoldType.Break,
            ItemType.ReapTool => HoldType.Reap,
            ItemType.Weapon => HoldType.Weapon,
            _ => HoldType.None,
        };
        if(!isSelect)
        {
            nowType = HoldType.None;
            spriteRenderer.enabled = false;
        }
        else
        {
            if (nowType == HoldType.Carry)
            {
                spriteRenderer.enabled = true;
                spriteRenderer.sprite = itemDetails.itemOnWorldSprite;
            }
            else
            {
                spriteRenderer.enabled = false;
            }    
        }
        SwetchAnimator(nowType);
    }
    private void BeforeSceneUnLoad()
    {
        spriteRenderer.enabled = false;
        SwetchAnimator(HoldType.None);
    }
    private void HarvestAtPlayerPosition(int itemID)
    {
        ItemDetails item = Inventorymanager.Instance.GetItemDetails(itemID);
        if (spriteRenderer.enabled == false)
        {
            StartCoroutine(showHarvestImage(item));
        }
    }
    private IEnumerator showHarvestImage(ItemDetails item)
    {
        spriteRenderer.enabled = true;
        spriteRenderer.sprite = item.itemOnWorldSprite;
        yield return new WaitForSeconds(1f);
        spriteRenderer.sprite = null;
        spriteRenderer.enabled = false;
    }
    private void SwetchAnimator(HoldType holdType)
    {
        foreach (var animlist in animatorTypes)
        {
           if(animlist.holdTypes == holdType)
           {
                animatorDictionary[animlist.bodyTypes.ToString()].runtimeAnimatorController = animlist.overrideController;
           }
           else if (animlist.holdTypes == HoldType.None)
           {
                animatorDictionary[animlist.bodyTypes.ToString()].runtimeAnimatorController = animlist.overrideController;
           }
        }

    }
}