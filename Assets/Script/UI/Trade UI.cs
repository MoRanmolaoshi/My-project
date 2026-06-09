using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Image = UnityEngine.UI.Image;
namespace Mor.Inventory 
{
    public class TradeUI : MonoBehaviour
    {
        public GameObject tradeUI;
        public Image itemIcon;
        public Text itemName;
        public InputField tradeNumber;
        public Button sumbit;
        public Button cancel;
        private ItemDetails itemDetails;
        private bool Sell;

        private void Awake()
        {
            tradeUI.SetActive(false);
        }
        /// <summary>
        /// 设置交易框信息
        /// </summary>
        /// <param name="itemDetails">物品信息</param>
        /// <param name="isSell">售出/买入</param>
        public void SetTradeUI(ItemDetails itemDetails, bool isSell)
        {
            itemIcon.sprite = itemDetails.itemIcon;
            itemName.text = itemDetails.itemName;
            this.itemDetails = itemDetails;
            Sell = isSell;
            tradeNumber.text = string.Empty;
        }
        public void CancelTrade()
        {
            tradeUI.SetActive(false);
        }
        public void SubmitTrade()
        {
            Inventorymanager.Instance.TradeItem(Convert.ToInt32(tradeNumber.text), itemDetails, Sell);
            //交易完成关闭弹窗（可选）
            tradeUI.SetActive(false);
        }
    }

}
