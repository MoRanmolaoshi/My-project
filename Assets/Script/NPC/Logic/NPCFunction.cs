using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCFunction : MonoBehaviour
{
    public InventoryBag_SO shopData;
    private bool isOpen;

    private void Update()
    {
        if (isOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            //关闭背包
            CloseShop();
        }
    }

    public void OpenShop()
    {
        isOpen = true;
        EventHandel.CallBaseBagEvent(SlotType.Shop, shopData);
        EventHandel.CallChangeGameState(GameState.Pause);
    }

    public void CloseShop()
    {
        isOpen = false;
        EventHandel.CallBaseCloseBagEvent(SlotType.Shop, shopData);
        EventHandel.CallChangeGameState(GameState.GamePlay);
    }
}
