using Mor.Save;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;

namespace Mor.Inventory 
{
    public class ItemManager : Singleton<ItemManager>,ISavable
    {
        public Item prefeb;
        public Item BounceItemPrefab;
        private Transform itemParent;
        private Transform furnitueParent;
        public Transform playerTransform;
        private Dictionary<string, List<SceneItem>> sceneInformationDict = new Dictionary<string, List<SceneItem>>();
        private Dictionary<string,List<SceneFurniture>> sceneFurnitureInDict = new Dictionary<string, List<SceneFurniture>>();

        public string Guid => GetComponent<DataGuid>().guid;
        private void Start()
        {
            ISavable iSavable = this;
            iSavable.RegistSavable();
        }
        private void OnEnable()
        {
            EventHandel.InstantiateItemInScene += EventHandel_InstantiateItemInScene;
            EventHandel.DropItemInScene += DropItemInScene;
            EventHandel.BeforeSceneUnLoad += BeforeSceneUnLoad;
            EventHandel.AfterSceneLoad += AfterSceneLoad;
            EventHandel.BuildFurnitue += BuildFurnitue;
            EventHandel.StartNewGame += StartNewGame;
            playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        }

        private void OnDisable()
        {
            EventHandel.InstantiateItemInScene -= EventHandel_InstantiateItemInScene;
            EventHandel.DropItemInScene -= DropItemInScene;
            EventHandel.BeforeSceneUnLoad -= BeforeSceneUnLoad;
            EventHandel.AfterSceneLoad -= AfterSceneLoad;
            EventHandel.BuildFurnitue -= BuildFurnitue;
            EventHandel.StartNewGame -= StartNewGame;
        }
        private void EventHandel_InstantiateItemInScene(Vector3 pos, int ID)
        {
            var item = Instantiate(BounceItemPrefab, pos, Quaternion.identity, itemParent);
            item.itemID = ID;
            item.GetComponent<ItemBounce>().InitBounceItem(pos, new Vector3(0,0.5f,0));
        }
        private void DropItemInScene(Vector3 mousePos, int ID, ItemType itemType)
        { 
            if (itemType == ItemType.Seed) 
                return;
            var item = Instantiate(BounceItemPrefab,playerTransform.position, Quaternion.identity, itemParent);
            item.itemID = ID;
            var dir = (mousePos - playerTransform.position).normalized;
            item.GetComponent<ItemBounce>().InitBounceItem(mousePos, dir);
        }
        private void BeforeSceneUnLoad()
        {
            GetAllSceneItems();
            GetAllSceneFurniture();
        }

        private void AfterSceneLoad()
        {
            itemParent = GameObject.FindWithTag("ItemParent").transform;
            furnitueParent = GameObject.FindWithTag("Furniture Parent").transform;
            RecreateAllItem();
            RecreateAllFurniture();
        }

        private void BuildFurnitue(int bluePrintID, Vector3 InitPos)
        {
            BluePrint item = Inventorymanager.Instance.BluePrintData.GetBluePrintFromID(bluePrintID);
            var furnitue = Instantiate(item.prefab,InitPos, Quaternion.identity, furnitueParent);
            if(furnitue.GetComponent<Box>())
            {
                furnitue.GetComponent<Box>().index = Inventorymanager.Instance.sceneBoxDict.Count;
                furnitue.GetComponent<Box>().InitBox(furnitue.GetComponent<Box>().index);
            }
        }
        private void StartNewGame(int index)
        {
            sceneInformationDict.Clear();
            sceneFurnitureInDict.Clear();
        }
        /// <summary>
        /// �������ݱ�����ֵ�
        /// </summary>
        private void GetAllSceneItems()
        {
            //��ȡ��ƷID��λ��
            List<SceneItem> currentSceneItems = new List<SceneItem>();
            foreach (var i in FindObjectsOfType<Item>())
            {
                SceneItem sceneItem = new SceneItem
                {
                    ID = i.itemID,
                    position = new SerializableVector3(i.transform.position),
                };

                currentSceneItems.Add(sceneItem);
            }
            //�ж��ֵ����Ƿ��иó�����������򸲸ǣ�û��������
            if (sceneInformationDict.ContainsKey(SceneManager.GetActiveScene().name))
            {
                sceneInformationDict[SceneManager.GetActiveScene().name] = currentSceneItems;
            }
            else
            {
                sceneInformationDict.Add(SceneManager.GetActiveScene().name, currentSceneItems);
            }
        }
        /// <summary>
        /// ��������Ʒ
        /// </summary>
        private void RecreateAllItem()
        {
            List<SceneItem> currentSceneItems = new List<SceneItem>();

            if (sceneInformationDict.TryGetValue(SceneManager.GetActiveScene().name, out currentSceneItems))
            {
                if (currentSceneItems != null)
                {
                    //�����Ʒ
                    foreach (var item in FindObjectsOfType<Item>())
                    {
                        Destroy(item.gameObject);
                    }
                    //�ؽ���Ʒ
                    foreach (var item in currentSceneItems)
                    {
                        Item newItem = Instantiate(prefeb, item.position.ToVector3(), Quaternion.identity, itemParent);
                        newItem.Init(item.ID);
                    }
                }
            }
        }
        /// <summary>
        /// �����мҾ���Ϣ�����ֵ�
        /// </summary>
        private void GetAllSceneFurniture()
        {
            var furnitures = new List<SceneFurniture>();
            foreach(var fur in FindObjectsOfType<Furniture>())
            {
                SceneFurniture sceneFurniture = new SceneFurniture
                {
                    furID = fur.furID,
                    furPos = new SerializableVector3(fur.transform.position),
                };
                if(fur.GetComponent<Box>() != null )
                {
                    sceneFurniture.boxIndex = fur.GetComponent<Box>().index;
                }
                furnitures.Add(sceneFurniture);
            }
            if (sceneFurnitureInDict.ContainsKey(SceneManager.GetActiveScene().name))
            {
                sceneFurnitureInDict[SceneManager.GetActiveScene().name] = furnitures;
            }
            else
            {
                sceneFurnitureInDict.Add(SceneManager.GetActiveScene().name, furnitures);
            }
        }
        /// <summary>
        /// ���´������мҾ�
        /// </summary>
        private void RecreateAllFurniture()
        {
            List<SceneFurniture> sceneFurnitures = new List<SceneFurniture>();
            if(sceneFurnitureInDict.TryGetValue(SceneManager.GetActiveScene().name, out sceneFurnitures))
            {
                if (sceneFurnitures != null)
                {
                    foreach (var furniture in FindObjectsOfType<Furniture>())
                    {
                        Destroy(furniture.gameObject);
                    }
                    foreach (var furniture in sceneFurnitures)
                    {
                        BluePrint bluePrint = Inventorymanager.Instance.BluePrintData.GetBluePrintFromID(furniture.furID);
                        if (bluePrint != null)
                        {
                            var fur = Instantiate(bluePrint.prefab, furniture.furPos.ToVector3(), Quaternion.identity, furnitueParent);
                            if(fur.GetComponent<Box>())
                            {
                                fur.GetComponent<Box>().InitBox(furniture.boxIndex);
                            }
                        }
                    }
                }
            }
        }

        public SaveData GenerateSaveData()
        {
            GetAllSceneFurniture();
            GetAllSceneItems();
            SaveData saveData = new SaveData();
            foreach(var furniture in sceneFurnitureInDict)
            {
                saveData.sceneFurnitureInDict.Add(furniture.Key, furniture.Value);
            }
            foreach(var item in sceneInformationDict)
            {
                saveData.sceneInformationDict.Add(item.Key, item.Value);
            }
            return saveData;
        }

        public void RestorData(SaveData saveData)
        {
            foreach(var furniture in saveData.sceneFurnitureInDict)
            {
                if(sceneFurnitureInDict.ContainsKey(furniture.Key))
                {
                    sceneFurnitureInDict[furniture.Key] = furniture.Value;
                }
            }
            RecreateAllFurniture();
            foreach(var item in saveData.sceneInformationDict)
            {
                if(sceneInformationDict.ContainsKey(item.Key))
                {
                    sceneInformationDict[item.Key] = item.Value;
                }
            }
            RecreateAllItem();
        }
    }
}


