using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Mor.Inventory
{
    [RequireComponent(typeof(SlotUI))]
    public class ShowItemTexUI : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
    {
        public InventoryUI inventoryUI;
        public SlotUI slotUI;
        private void Awake()
        {
            inventoryUI = GetComponentInParent<InventoryUI>();
            slotUI = GetComponent<SlotUI>();
        }
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (slotUI.itemDetails != null)
            {
                inventoryUI.ItemText.GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0);
                inventoryUI.ItemText.gameObject.transform.position = slotUI.gameObject.transform.position + Vector3.up * 60;
                inventoryUI.ItemText.gameObject.SetActive(true);
                inventoryUI.ItemText.SetUpText(slotUI.itemDetails, slotUI.slotType);

                if(slotUI.itemDetails.itemType == ItemType.Furniture)
                {
                    inventoryUI.ItemText.ShowMaterialsText(slotUI.itemDetails.itemID);
                    inventoryUI.ItemText.materialsText.gameObject.SetActive(true);
                }
                else
                {
                    inventoryUI.ItemText.materialsText.gameObject.SetActive(false);
                }
            }
            else
            {
                inventoryUI.ItemText.gameObject.SetActive(false);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            inventoryUI.ItemText.gameObject.SetActive(false);
        }
    }
}
