using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Mor.Inventory
{
    public class ItemPickUp : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            Item item = collision.GetComponent<Item>();
            if (item != null)
            {
                
                if (item.itemDetails.canPickedUp)
                {
                    //拾取物品添加到背包
                    Inventorymanager.Instance.AddItem(item,true);
                    EventHandel.CallGetAudioDetailsBbySoundName(SoundName.Pickup);
                }
            }
        }
    }

}
