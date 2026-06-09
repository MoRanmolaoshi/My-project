using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "DataSO/BluePrintDataSO")]
public class BluePrintData_SO : ScriptableObject
{ 
    public List<BluePrint> bluePrintsData = new List<BluePrint>();
    
    public BluePrint GetBluePrintFromID(int ID)
    {
        return bluePrintsData.Find(b => b.bluePrintID == ID);
    }
}
