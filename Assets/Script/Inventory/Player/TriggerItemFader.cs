using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class TriggerItemFader : MonoBehaviour
{
    private SortingGroup sortingGroup;
    private void Awake()
    {
        sortingGroup = GetComponent<SortingGroup>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        ItemFader[] itemFaders = collision.GetComponentsInChildren<ItemFader>();
        if (itemFaders.Length > 0)
        {
            foreach (var item in itemFaders)
            {
                item.FadeOut();
            }
        }
        if(collision.CompareTag("Stall"))
        {
            sortingGroup.sortingOrder = 2;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        ItemFader[] itemFaders = collision.GetComponentsInChildren<ItemFader>();
        if (itemFaders.Length > 0)
        {
            foreach (var item in itemFaders)
            {
                item.FadeIn();
            }
        }
        if (collision.CompareTag("Stall"))
        {
            sortingGroup.sortingOrder = 0;
        }
    }
}
