using Mor.Save;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
namespace Mor.Save
{
    public class SaveManager : Singleton<SaveManager>
    {
        public List<ISavable> gameSavableList = new List<ISavable>();
        public List<SaveSlot> saveSlots = new List<SaveSlot>(new SaveSlot[3]);
        private string JsonFloder;
        private int currentIndex;
        protected override void Awake()
        {
            base.Awake();
            JsonFloder = Application.persistentDataPath + "/Data Save/";
            ReadGameData();
        }
        private void OnEnable()
        {
            EventHandel.StartNewGame += StartNewGame;
            EventHandel.EndGame += EndGame;
        }

        private void EndGame()
        {
            Save(currentIndex);
        }

        private void OnDisable()
        {
            EventHandel.StartNewGame -= StartNewGame;
            EventHandel.EndGame -= EndGame;
        }
        private void Update()
        {
            if(Input.GetKeyDown(KeyCode.I))
            {
                Save(currentIndex);
            }
            if(Input.GetKeyDown(KeyCode.O))
            {
                Load(currentIndex);
            }
        }
        private void StartNewGame(int index)
        {
            currentIndex = index;
        }

        public void RegistSavable(ISavable savable)
        {
            if (!gameSavableList.Contains(savable))
            {
                gameSavableList.Add(savable);
            }
        }
        private void ReadGameData()
        {
            if (Directory.Exists(JsonFloder))
            {
                for (int i = 0; i < saveSlots.Count; i++)
                {
                    var resultPath = JsonFloder + "Mor" + i + "Data";
                    if (File.Exists(resultPath))
                    {
                        var stringData = File.ReadAllText(resultPath);
                        var jsonData = JsonConvert.DeserializeObject<SaveSlot>(stringData);
                        if (jsonData != null)
                        {
                            saveSlots[i] = jsonData;
                        }
                    }
                }
            }
        }
        private void Save(int index)
        {
            SaveSlot saveSlot = new SaveSlot();
            foreach (var savable in gameSavableList)
            {
                saveSlot.SlotSaveData.Add(savable.Guid,savable.GenerateSaveData());
            }
            saveSlots[index] = saveSlot;

            var resultFloder = JsonFloder + "Mor" + index + "Data";
            var jsonData = JsonConvert.SerializeObject(saveSlots[index],Formatting.Indented);
            if(!File.Exists(resultFloder))
            {
                Directory.CreateDirectory(JsonFloder);
            }
            File.WriteAllText(resultFloder, jsonData);
            Debug.Log("save" + index);
        }
        public void Load(int index)
        {
            currentIndex = index;
            var resultFloder = JsonFloder + "Mor" + index + "Data";
            var stringData = File.ReadAllText(resultFloder);
            var jsonData = JsonConvert.DeserializeObject<SaveSlot>(stringData);
            foreach(var savable in gameSavableList)
            {
                savable.RestorData(jsonData.SlotSaveData[savable.Guid]);
            }
        }
    }
}

