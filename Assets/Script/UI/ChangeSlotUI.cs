using Mor.Inventory;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(SlotUI))]
public class ChangeSlotUI : MonoBehaviour
{
    public KeyCode key;
    private SlotUI slotUI;
    public bool canUse;
    private void OnEnable()
    {
        EventHandel.ChangeGameState += ChangeGameState;
    }
    private void OnDisable()
    {
        EventHandel.ChangeGameState -= ChangeGameState;
    }
    private void Awake()
    {
        slotUI = GetComponent<SlotUI>();
        canUse = true;
    }
    private void Update()
    {
        if (Input.GetKeyDown(key) && canUse)
        {
            if (slotUI.itemDetails != null)
            {
                slotUI.isSelect = !slotUI.isSelect;
                if (slotUI.isSelect)
                {
                    slotUI.inventoryUI.HighLigthChoice(slotUI);
                }
                else
                {
                    slotUI.inventoryUI.HighLigthChoice(null);
                }
                EventHandel.CallOnSelectSlot(slotUI.itemDetails, slotUI.isSelect);
            }
        }
    }
    private void ChangeGameState(GameState gameState)
    {
        canUse = gameState == GameState.GamePlay;
    }

}
