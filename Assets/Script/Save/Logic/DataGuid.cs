using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
[ExecuteAlways]
public class DataGuid : MonoBehaviour
{
    public string guid;

    private void Start()
    {
        GetGuid();
    }
    public void GetGuid()
    {
        if(guid ==string.Empty)
        {
            guid = System.Guid.NewGuid().ToString();
        }
    }
}
