using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
namespace Mor.Save 
{
    public interface ISavable
    {
        string Guid { get; }
        void RegistSavable()
        {
            SaveManager.Instance.RegistSavable(this);
        }
        
        SaveData GenerateSaveData();

        void RestorData(SaveData saveData);
    }
}

