using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "ItemDataList_SO",menuName = "DataSO/ItemDataList_SO")]
public class ItemDataList_SO :ScriptableObject
{
    public List<ItemDetails> itemDetailsList;
}
