using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mor.Crop;
namespace Mor.Inventory
{
    public class Item : MonoBehaviour
    {
        [HideInInspector] public bool hasBeenCollected;
        public int itemID;
        public SpriteRenderer SpriteRenderer;
        public ItemDetails itemDetails;
        public BoxCollider2D BoxCollider2D;
        private void Awake()
        {
            SpriteRenderer = GetComponentInChildren<SpriteRenderer>();
            BoxCollider2D = GetComponent<BoxCollider2D>();
        }
        private void Start()
        {
            if (itemID != 0)
            {
                Init(itemID);
            }
        }
        public void Init(int id)
        {
            itemID = id;

            //通过Inventory获取物品信息
            itemDetails = Inventorymanager.Instance.GetItemDetails(itemID);
            if (itemDetails != null)
            {
                SpriteRenderer.sprite = itemDetails.itemOnWorldSprite != null ? itemDetails.itemOnWorldSprite :itemDetails.itemIcon;

                //修改碰撞体积尺寸
                Vector2 newSize = new Vector2(SpriteRenderer.bounds.size.x,SpriteRenderer.bounds.size.y);
                BoxCollider2D.size = newSize;
                BoxCollider2D.offset = new Vector2(0, SpriteRenderer.sprite.bounds.center.y);
            }
            if(itemDetails.itemType == ItemType.ReapableScenery)
            {
                gameObject.AddComponent<ReapItem>();
                gameObject.GetComponent<ReapItem>().InitCropData(itemID);
                gameObject.AddComponent<ItemInteractive>();
            }
        }
    }

}

