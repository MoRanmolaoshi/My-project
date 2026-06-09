using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;
using DG.Tweening;
namespace Mor.Inventory 
{
    public class InventoryUI : MonoBehaviour
    {
        private int currentIndex = 0;
        private KeyCode key;
        [Header("物品拖拽")]
        public Image DragImage;
        public ItemTextUI ItemText;
        [Header("玩家UI")]
        [SerializeField] private GameObject BagUI;
        [SerializeField] SlotUI[] slotUIs;
        public TextMeshProUGUI playerCoin;
        [Header("通用背包")]
        [SerializeField] private GameObject BaseBagUI;
        public GameObject baseShopSlotPrefab;
        public GameObject baseBoxSlotPrefab;
        public TradeUI tradeUI;
        private SlotUI[] playerSlotUIs;
        private List<SlotUI> baseBagSlotUIs;
        private InputSystem inputSystem;
        public bool bagOpen;
        private bool boxOpen;
        [Header("提示面板")]
        public GameObject promptPart;
        public TextMeshProUGUI promptWord;
        private void Awake()
        {
            inputSystem = new InputSystem();
        }
        private void OnEnable()
        {
            EventHandel.UpDataInventoryUI += ListenUpDataInventoryUI;
            EventHandel.BeforeSceneUnLoad += BeforeSceneUnLoad;
            EventHandel.BaseBagOpenEvent += BaseBagOpenEvent;
            EventHandel.BaseBagCloseEvent += BaseBagCloseEvent;
            EventHandel.SellItem += SellItem;
            EventHandel.PromptingInformation += PromptingInformation;
            inputSystem.Enable();
        }
        private void OnDisable()
        {
            EventHandel.UpDataInventoryUI -= ListenUpDataInventoryUI;
            EventHandel.BeforeSceneUnLoad -= BeforeSceneUnLoad;
            EventHandel.BaseBagOpenEvent -= BaseBagOpenEvent;
            EventHandel.BaseBagCloseEvent -= BaseBagCloseEvent;
            EventHandel.SellItem -= SellItem;
            EventHandel.PromptingInformation -= PromptingInformation;
            inputSystem.Disable();
        }
        private void Update()
        {
            inputSystem.UI.Bag.started += BagOpen;
            float x = Input.GetAxis("Mouse ScrollWheel");
            if (x != 0)
            {
                ScrollChoice(x);
            }
            //获取鼠标的滚动
            //if(Input.anyKeyDown)
            //{
            //    foreach(KeyCode keyCode in System.Enum.GetValues(typeof(KeyCode)))
            //    {
            //        if(Input.GetKeyDown(keyCode))
            //        {
            //            key = keyCode;
            //            break;
            //        }
            //    }
            //}
        }

        private void BeforeSceneUnLoad()
        {
            HighLigthChoice(null);
        }
        /// <summary>
        /// 监听更新背包UI
        /// </summary>
        /// <param name="location">存储数据的位置</param>
        /// <param name="list">存储数据的列表</param>
        private void ListenUpDataInventoryUI(InventoryLocation location, List<InventoryItem> list)
        {
            switch (location)
            {
                case InventoryLocation.playerBag:
                    for(int i = 0;i<list.Count;i++)
                    {
                        if (list[i].itemAmount > 0)
                        {
                            var item = Inventorymanager.Instance.GetItemDetails(list[i].itemID);
                            slotUIs[i].UpDateSlot(item,list[i].itemAmount);
                        }
                        else
                        {
                            slotUIs[i].UpdateEmpetySlot();
                        }
                    }
                    break;
                case InventoryLocation.Shop:
                    for (int i = 0; i < baseBagSlotUIs.Count; i++)
                    {
                        if (list[i].itemAmount > 0)
                        {
                            var item = Inventorymanager.Instance.GetItemDetails(list[i].itemID);
                            baseBagSlotUIs[i].UpDateSlot(item, list[i].itemAmount);
                        }
                        else
                        {
                            baseBagSlotUIs[i].UpdateEmpetySlot();
                        }
                    }
                    break;
                case InventoryLocation.Box:
                    for (int i = 0; i < baseBagSlotUIs.Count; i++)
                    {
                        if (list[i].itemAmount > 0)
                        {
                            var item = Inventorymanager.Instance.GetItemDetails(list[i].itemID);
                            baseBagSlotUIs[i].UpDateSlot(item, list[i].itemAmount);
                        }
                        else
                        {
                            baseBagSlotUIs[i].UpdateEmpetySlot();
                        }
                    }
                    break;
            }
            playerCoin.text = Inventorymanager.Instance.playerCost.ToString();
        }
        /// <summary>
        /// 打开商店/箱子面板
        /// </summary>
        /// <param name="slot">容器类型</param>
        /// <param name="shopData">商品/箱子数据</param>
        private void BaseBagOpenEvent(SlotType slotType, InventoryBag_SO shopData)
        {
            GameObject prefab = slotType switch
            {
                SlotType.Shop => baseShopSlotPrefab,
                SlotType.Box => baseBoxSlotPrefab,
                _ => null
            };
            BaseBagUI.SetActive(true);
            baseBagSlotUIs = new List<SlotUI>();
            for(int i = 0; i < shopData.itemList.Count; i++)
            {
                var slotUI = Instantiate(prefab,BaseBagUI.transform.GetChild(0)).GetComponent<SlotUI>();
                slotUI.itemUIIndex = i;
                //Debug.Log(slotUI.itemDetails.itemID);
                baseBagSlotUIs.Add(slotUI);
            }
            switch (slotType)
            { 
                case SlotType.Shop:
                    BagUI.GetComponent<RectTransform>().anchoredPosition = new Vector3(-200, 170, 0);
                    BagUI.gameObject.SetActive(true);
                    bagOpen = true;
                    break;
                case SlotType.Box:
                    BagUI.GetComponent<RectTransform>().anchoredPosition = new Vector3(-200, 170, 0);
                    BagUI.gameObject.SetActive(true);
                    boxOpen = true;
                    bagOpen = true;
                    break;
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(BaseBagUI.GetComponent<RectTransform>());
            ListenUpDataInventoryUI(InventoryLocation.Shop, shopData.itemList);
        }
        /// <summary>
        /// 关闭商店/箱子面板
        /// </summary>
        /// <param name="slot">容器类型</param>
        /// <param name="shopData">商品/箱子数据</param>
        private void BaseBagCloseEvent(SlotType slot, InventoryBag_SO shopData)
        {
            BaseBagUI.SetActive(false);
            bagOpen = false;
            BagUI.SetActive(false);
            ItemText.gameObject.SetActive(false);
            HighLigthChoice(null);
            foreach(var baseslot in baseBagSlotUIs)
            {
                Destroy(baseslot.gameObject);
            }
            baseBagSlotUIs.Clear();
            switch (slot)
            {
                case SlotType.Shop:
                    BagUI.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 170, 0);
                    break;
                case SlotType.Box:
                    BagUI.GetComponent<RectTransform>().anchoredPosition = new Vector3(0, 170, 0);
                    boxOpen = false;
                    break;
            }
        }
        private void SellItem(ItemDetails itemDetails, bool isSell)
        {
            tradeUI.SetTradeUI(itemDetails, isSell);
            tradeUI.gameObject.SetActive(true);
        }
        private void PromptingInformation(string word)
        {
            StartCoroutine(waitPromptingWorldShow(word));
        }
        private IEnumerator waitPromptingWorldShow(string word)
        {
            promptWord.text = word;
            promptPart.SetActive(true);
            yield return new WaitForSeconds(3f);
            promptPart.SetActive(false);
        }
        private void Start()
        {
            for(int i = 0; i < slotUIs.Length; i++)
            {
                slotUIs[i].itemUIIndex = i;
            }
            bagOpen = BagUI.activeInHierarchy;
        }
        //打开/关闭玩家背包UI
        public void OpenBag()
        {
            bagOpen = !bagOpen;
            EventHandel.CallBagIsOpen(bagOpen);
            BagUI.SetActive(bagOpen);
        }
        public void BagOpen(InputAction.CallbackContext context)
        {
            bagOpen = !bagOpen;
            EventHandel.CallBagIsOpen(bagOpen);
            BagUI.SetActive(bagOpen);
        }
        /// <summary>
        /// 选中物品时高亮显示
        /// </summary>
        public void HighLigthChoice(SlotUI selectedSlot, bool checkDelivery = true)
        {
            foreach (var slot in slotUIs)
            {
                if (slot == selectedSlot)
                {
                    slot.highlightImage.gameObject.SetActive(slot.isSelect);
                    EventHandel.CallGetItemIndex(slot.itemUIIndex);
                }
                else
                {
                    slot.isSelect = false;
                    slot.highlightImage.gameObject.SetActive(false);
                }
            }
            if (baseBagSlotUIs != null)
            {
                foreach (var slot in baseBagSlotUIs)
                {
                    if (slot == selectedSlot)
                    {
                        slot.highlightImage.gameObject.SetActive(slot.isSelect);
                        EventHandel.CallGetItemIndex(slot.itemUIIndex);
                    }
                    else
                    {
                        slot.isSelect = false;
                        slot.highlightImage.gameObject.SetActive(false);
                    }
                }
            }
            if (checkDelivery && selectedSlot != null)
            {
                DeliveryItem(selectedSlot);
            }
        }
        /// <summary>
        /// 快捷转移物品
        /// </summary>
        private void DeliveryItem(SlotUI slot)
        {
            if (!boxOpen || !bagOpen)
                return;
            if (!Input.GetKey(KeyCode.LeftShift))
                return;

            InventoryBag_SO targetBag;
            string targetName;
            switch (slot.slotType)
            {
                case SlotType.Bag:
                    targetBag = Inventorymanager.Instance.currentBox;
                    targetName = "箱子";
                    break;
                case SlotType.Box:
                    targetBag = Inventorymanager.Instance.playerBag;
                    targetName = "背包";
                    break;
                default:
                    return;
            }

            if (!Inventorymanager.Instance.CanAcceptItem(slot.itemDetails.itemID, targetBag))
            {
                EventHandel.CallPromptingInformation($"{targetName}已满");
                return;
            }
            
            Inventorymanager.Instance.AddItemData(slot.itemDetails.itemID, slot.slotAmount, targetBag);

            InventoryBag_SO sourceBag = slot.slotType == SlotType.Bag ? Inventorymanager.Instance.playerBag : Inventorymanager.Instance.currentBox;
            sourceBag.itemList[slot.itemUIIndex] = new InventoryItem();

            EventHandel.CallUpDataInventoryUI(InventoryLocation.Box, Inventorymanager.Instance.currentBox.itemList);
            EventHandel.CallUpDataInventoryUI(InventoryLocation.playerBag, Inventorymanager.Instance.playerBag.itemList);
        }
        /// <summary>
        /// 通过按键切换物品
        /// </summary>
        /// <param name="keyCode">按键的键码</param>
        //private void ChoiceSlotByBoutton(KeyCode keyCode)
        //{

        //}
        /// <summary>
        /// 通过滚轮切换当前选中的物品
        /// </summary>
        /// <param name="x"></param>
        private void ScrollChoice(float x)
        {
            bool isNull = false;
            for(int i = 0; i < 10; i++)
            {
                if (slotUIs[i].itemDetails != null)
                {
                    isNull = false;
                    break;
                }
                else
                {
                    isNull = true;
                }
            }
            if (!isNull)
            {
                if (x > 0)
                {
                    currentIndex--;
                    if (currentIndex < 0)
                    {
                        currentIndex = 9;
                    }
                    while (slotUIs[currentIndex].itemDetails == null)
                    {
                        currentIndex--;
                    }
                }
                else
                {
                    currentIndex++;
                    if (currentIndex > 9)
                    {
                        currentIndex = 0;
                    }
                    while (slotUIs[currentIndex].itemDetails == null)
                    {
                        currentIndex++;
                    }
                }
            }
            slotUIs[currentIndex].OnPointerClick();
            EventHandel.CallOnSelectSlot(slotUIs[currentIndex].itemDetails, slotUIs[currentIndex].isSelect);
        }
    }
}