using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Mor.Inventory 
{
    public class Box : MonoBehaviour
    {
        private PolygonCollider2D polcollider2D;
        private GameObject sign;
        public SpriteRenderer spriteRenderer;
        private InputSystem inputSystem;
        private bool canOpen;
        public int index;
        [SerializeField] private bool isOpen;
        [Header("Box图片")]
        public Sprite closeSprite;
        public Sprite openSprite;
        [Header("Box数据")]
        public InventoryBag_SO boxDataTemplateSO;
        public InventoryBag_SO boxData;
        private void Awake()
        {
            polcollider2D = GetComponent<PolygonCollider2D>();
            sign = transform.GetChild(0).gameObject;
            spriteRenderer = GetComponent<SpriteRenderer>();
            inputSystem = new InputSystem();
        }
        private void OnEnable()
        {
            if (boxData == null)
            {
                boxData = Instantiate(boxDataTemplateSO);
            }
            inputSystem.Enable();
            inputSystem.Player.Box.started += OpenBox;
            inputSystem.UI.BoxClose.started += CloseBox;
        }
        private void OnDisable()
        {
            inputSystem.Disable();
            inputSystem.Player.Box.started -= OpenBox;
            inputSystem.UI.BoxClose.started -= CloseBox;
        }
        private void Update()
        {
            if (canOpen)
            {
                inputSystem.Enable();
            }
            else
            {
                inputSystem.Disable();
            }
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            sign.SetActive(true);
            canOpen = true;
        }
        private void OnTriggerExit2D(Collider2D collision)
        {
            sign.SetActive(false);
            canOpen = false;
        }
        private void OpenBox(UnityEngine.InputSystem.InputAction.CallbackContext obj)
        {
            sign.SetActive(false);
            EventHandel.CallChangeGameState(GameState.Pause);
            if (!isOpen)
            {
                EventHandel.CallBaseBagEvent(SlotType.Box, boxData);
                EventHandel.CallGetBoxData(boxData);
                isOpen = true;
            }
            else
            {
                CloseBox();
                return;
            }
            spriteRenderer.sprite = isOpen ? openSprite : closeSprite;
        }
        private void CloseBox(UnityEngine.InputSystem.InputAction.CallbackContext obj)
        {
            if (obj.started)
            {
                CloseBox();
            }
        }
        public void CloseBox()
        {
            isOpen = false;
            sign.SetActive(true);
            EventHandel.CallChangeGameState(GameState.GamePlay);
            EventHandel.CallBaseCloseBagEvent(SlotType.Box, boxData);
            spriteRenderer.sprite = isOpen ? openSprite : closeSprite;
        }
        /// <summary>
        /// 初始化箱子中的数据
        /// </summary>
        /// <param name="index">箱子编号</param>
        public void InitBox(int index)
        {
            this.index = index;
            string key = this.index + this.name;
            if (Inventorymanager.Instance.sceneBoxDict.ContainsKey(key))
            {
                boxData.itemList = Inventorymanager.Instance.GetInventory(key);
            }
            else 
            {
                Inventorymanager.Instance.AddBoxInDict(this);
            }
        }
    }
}
