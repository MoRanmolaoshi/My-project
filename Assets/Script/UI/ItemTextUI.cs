using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Mor.Inventory;
using Unity.VisualScripting;

public class ItemTextUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI typeText;
    [SerializeField] private TextMeshProUGUI informationText;
    [SerializeField] private Text priceText;
    [SerializeField] private GameObject bottomObject;
    public GameObject materialsText;
    public BluePrintData_SO BluePrintData;
    [SerializeField] private List<GameObject> materialsList;
    public void SetUpText(ItemDetails itemDetails,SlotType slotType)
    {
        nameText.text = itemDetails.itemName;
        informationText.text = itemDetails.itemInfomation;
        
        typeText.text = GetItemType(itemDetails.itemType);
        if(itemDetails.itemType == ItemType.Seed|| itemDetails.itemType == ItemType.Furniture|| itemDetails.itemType == ItemType.Commodity)
        {
            
            bottomObject.SetActive(true);
            var itemPrice = itemDetails.itemPrice;
            if(slotType == SlotType.Bag|| slotType == SlotType.Box)
            {
                itemPrice = (int)(itemPrice*itemDetails.sellPercentage);
            }
            priceText.text = itemPrice.ToString();
            
        }
        else
        {
            bottomObject.SetActive(false);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
    }
    private string GetItemType(ItemType itemType)
    {
        return itemType switch
        {
            ItemType.Seed => "种子",
            ItemType.Furniture => "家具",
            ItemType.Commodity => "商品",
            ItemType.BreakTool => "工具",
            ItemType.ChopTool => "工具",
            ItemType.CollectTool=> "工具",
            ItemType.HoeTool => "工具",
            ItemType.WaterTool => "工具",
            _ => "无"
        };
    }
    /// <summary>
    /// 显示合成材料文本,根据蓝图ID获取配方信息并显示所需材料和数量，数量不足时显示红色
    /// </summary>
    /// <param name="ID">蓝图ID</param>
    public void ShowMaterialsText(int ID)
    {
        var item = BluePrintData.GetBluePrintFromID(ID);
        for (int i = 0; i < materialsList.Count; i++)
        {
            if(item.materials.Length <= i)
            {
                for(int j = i; j < materialsList.Count;j++)
                {
                    materialsList[j].SetActive(false);
                }
                break;
            }
            if (item.materials[i].itemID != 0)
            {
                materialsList[i].GetComponent<Image>().sprite = Inventorymanager.Instance.GetItemDetails(item.materials[i].itemID).itemIcon;
                if (Inventorymanager.Instance.SearchSameItemAmount(item.materials[i].itemID, Inventorymanager.Instance.playerBag) >= item.materials[i].itemAmount)
                {
                    materialsList[i].transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = Color.white;
                }
                else
                {
                    materialsList[i].transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = Color.red;
                }
                materialsList[i].transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = item.materials[i].itemAmount.ToString();
                materialsList[i].SetActive(true);
            }
            else
            {
                materialsList[i].SetActive(false);
            }
        }
    }
}
