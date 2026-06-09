using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using Unity.VisualScripting;
using System;
namespace Mor.Inventory 
{
    public class SlotUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [Header("槽位UI")]
        [SerializeField] private Image slotIamge;
        [SerializeField] private TextMeshProUGUI amountText;
        public Image highlightImage;
        [SerializeField] private Button selectButton;
        [Header("槽位属性")]
        public SlotType slotType;
        public bool isSelect;
        public ItemDetails itemDetails;
        public int slotAmount;
        public int itemUIIndex;
        public InventoryUI inventoryUI;
        public InventoryBag_SO playerBag;
        private void Start()
        {
            if (itemDetails == null)
            {
                UpdateEmpetySlot();
            }
            inventoryUI = GetComponentInParent<InventoryUI>();
        }
        /// <summary>
        /// 更新槽位时显示图片
        /// </summary>
        /// <param name="item">物品信息</param>
        /// <param name="Amount">物品数量</param>
        public void UpDateSlot(ItemDetails item, int Amount)
        {
            itemDetails = item;
            slotIamge.enabled = true;
            slotIamge.sprite = item.itemIcon;
            amountText.text = Amount.ToString();
            slotAmount = Amount;
            selectButton.interactable = true;
        }
        /// <summary>
        /// 空槽位时隐藏图片
        /// </summary>
        public void UpdateEmpetySlot()
        {
            if (isSelect)
            {
                isSelect = false;
                inventoryUI.HighLigthChoice(null);
                EventHandel.CallOnSelectSlot(itemDetails, isSelect);
            }
            itemDetails = null;
            slotIamge.enabled = false;
            amountText.text = string.Empty;
            highlightImage.gameObject.SetActive(false);
            selectButton.interactable = false;
        }
        //点击槽位
        public void OnPointerClick()
        {
            if (itemDetails.itemID == 0)
            {
                //Debug.Log("222");
                return;
            }
            isSelect = !isSelect;
            if(slotType == SlotType.Bag)
            {
                EventHandel.CallOnSelectSlot(itemDetails, isSelect);
            }
            inventoryUI.HighLigthChoice(this);
        }
        //物品开始拖拽
        public void OnBeginDrag(PointerEventData eventData)
        {
            if (slotAmount != 0)
            {
                inventoryUI.DragImage.enabled = true;
                inventoryUI.DragImage.sprite = itemDetails.itemIcon;
                isSelect = true;
                inventoryUI.DragImage.SetNativeSize();
                inventoryUI.HighLigthChoice(this, false);
            }
        }
        //物品拖拽中
        public void OnDrag(PointerEventData eventData)
        {
            inventoryUI.DragImage.transform.position = Input.mousePosition;
        }
        //物品结束拖拽
        public void OnEndDrag(PointerEventData eventData)
        {
            //Debug.Log(eventData.pointerCurrentRaycast.gameObject);
            inventoryUI.DragImage.enabled = false;
            isSelect = false;
            inventoryUI.HighLigthChoice(this, false);
            //上架/交换/商店。
            if(eventData.pointerCurrentRaycast.gameObject!=null)
            {
                if (eventData.pointerCurrentRaycast.gameObject.GetComponent<SlotUI>() != null)
                {
                    var targetSlot = eventData.pointerCurrentRaycast.gameObject.GetComponent<SlotUI>();
                    var targetIndex = targetSlot.itemUIIndex;
                    //在背包槽位范围内进行交换
                    if (slotType == SlotType.Bag && targetSlot.slotType == SlotType.Bag)
                    {
                        Inventorymanager.Instance.SwitchSlot(itemUIIndex, targetIndex, SlotType.Bag);
                    }
                    //卖出物品
                    if(slotType == SlotType.Bag && targetSlot.slotType == SlotType.Shop)
                    {
                        Inventorymanager.Instance.GetIndex(itemUIIndex, 0);
                        EventHandel.CallSellItem(itemDetails,true);
                    }
                    //购买物品
                    if(slotType == SlotType.Shop && targetSlot.slotType == SlotType.Bag)
                    {
                        EventHandel.CallSellItem(itemDetails, false);
                        Inventorymanager.Instance.GetIndex(0,targetIndex);
                    }
                    //箱子中的物品与背包中的物品交换
                    if (slotType != SlotType.Shop && targetSlot.slotType != SlotType.Shop && slotType != targetSlot.slotType)
                    {
                        Inventorymanager.Instance.SwitchSlot(slotType, itemUIIndex, targetSlot.slotType, targetIndex);
                    }
                    if(slotType == SlotType.Box && targetSlot.slotType == SlotType.Box)
                    {
                        Inventorymanager.Instance.SwitchSlot(itemUIIndex, targetIndex, SlotType.Box);
                    }
                }
            }
            //丢弃到世界地图
            //else
            //{
            //    if(itemDetails.canDropped)
            //    {
            //        var pos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -Camera.main.transform.position.z));
            //        EventHandel.CallInstantiateItemInScene(pos, itemDetails.itemID);
            //    }
            //}
        }

    }

}