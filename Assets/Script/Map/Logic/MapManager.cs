using Mor.Crop;
using Mor.Save;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
namespace Mor.Map
{
	public class MapManager : Singleton<MapManager>,ISavable
	{
		[Header("��Ƭ�л���Ϣ")]
		public RuleTile digTile;
		public RuleTile wetTile;
		private Tilemap digTileMap;
		private Tilemap wetTileMap;
		[Header("��ͼ��Ϣ")]
		public List<MapData_SO> mapDatas;
		//����������Ϣ���ֵ�
		private Dictionary<string, TileItems> tileDetailsDict = new Dictionary<string, TileItems>();
		//�洢��ǰ�����Ƿ�Ϊ��һ�μ��ص��ֵ�
		private Dictionary<string,bool> fristLoadSceneDict = new Dictionary<string,bool>();
		private Grid currentGrid;
		private Season currentSeason;
		//�Ӳ��б�
		private List<ReapItem> reapItems;

		public string Guid => GetComponent<DataGuid>().guid;

        private void OnEnable()
		{
			EventHandel.ExecuteActionAfterAnimation += ExecuteActionAfterAnimation;
			EventHandel.AfterSceneLoad += AfterSceneLoad;
            EventHandel.HSInformation += HSInformation;
			EventHandel.RefashCurrentMap += ReFreshMap;
		}
        private void OnDisable()
		{
			EventHandel.ExecuteActionAfterAnimation -= ExecuteActionAfterAnimation;
			EventHandel.AfterSceneLoad -= AfterSceneLoad;
            EventHandel.HSInformation -= HSInformation;
            EventHandel.RefashCurrentMap -= ReFreshMap;
        }
		private void Start()
		{
			ISavable savable = this;
			savable.RegistSavable();
			foreach (var item in mapDatas)
			{
				fristLoadSceneDict.Add(item.sceneName, true);
				InitTileDetailsDict(item);
			}
		}
		/// <summary>
		/// ��Ʒʵ��ִ��Ч��
		/// </summary>
		/// <param name="mouseWorldPos">�����������</param>
		/// <param name="itemDetails">��Ʒ��Ϣ</param>
		private void ExecuteActionAfterAnimation(Vector3 mouseWorldPos, ItemDetails itemDetails)
		{
			var mousGridPos = currentGrid.WorldToCell(mouseWorldPos);
			var currentTile = GetTileItemsFromMousePos(mousGridPos);
			if (currentTile != null)
			{
                CropBase crop = GetCropBase(mouseWorldPos);
                if (itemDetails != null)
				{
                    //WORKFLLOW:��Ʒʵ��ʹ�ù���
                    switch (itemDetails.itemType)
                    {
                        case ItemType.Commodity:
                            EventHandel.CallDropItemInScene(mouseWorldPos, itemDetails.itemID,itemDetails.itemType);
							EventHandel.CallGetAudioDetailsBbySoundName(SoundName.Pickup);
                            break;
                        case ItemType.HoeTool:
                            SetDigTile(currentTile);
                            currentTile.canDig = false;
                            currentTile.canDrop = false;
                            currentTile.DaySinceDig = 0;
							//��Ч����
							EventHandel.CallGetAudioDetailsBbySoundName(SoundName.Hoe);
                            break;
                        case ItemType.WaterTool:
                            SetWetTile(currentTile);
                            currentTile.DaySinceWater = 0;
                            currentTile.canDig = false;
                            currentTile.canDrop = false;
							EventHandel.CallGetAudioDetailsBbySoundName(SoundName.Water);
                            break;
						case ItemType.Seed:
							EventHandel.CallPlantSeedEvent(itemDetails.itemID, currentTile);
							EventHandel.CallDropItemInScene(mousGridPos,itemDetails.itemID,itemDetails.itemType);
							currentTile.canDrop = false;
							currentTile.DaySeedUP = 0;
							EventHandel.CallGetAudioDetailsBbySoundName(SoundName.Plant);
							break;
						case ItemType.CollectTool:
                            //ִ���ո��
                            crop.ProcessToolAction(itemDetails, currentTile);
							break;
                        case ItemType.ChopTool:
						case ItemType.BreakTool:
							//ִ���ո��
							crop?.ProcessToolAction(itemDetails, crop.currentTile);
							EventHandel.CallGetAudioDetailsBbySoundName(SoundName.Basket);
							break;
						case ItemType.ReapTool:
							for(int i = 0; i < reapItems.Count; i++)
							{
								EventHandel.CallParticleEffectEven(ParticaleEffect.ReapableScenery,reapItems[i].transform.position + Vector3.up);
								reapItems[i].SpwanHarvestAmount();
								Destroy(reapItems[i].gameObject);
							}
							EventHandel.CallGetAudioDetailsBbySoundName(SoundName.Reap);
							break;
						case ItemType.Furniture:
							EventHandel.CallBuildFurnitue(itemDetails.itemID, mouseWorldPos);
							EventHandel.CallGetAudioDetailsBbySoundName(SoundName.Plant);
							break;
                    }
                }
			}
		}
		/// <summary>
		/// ��������֮���ȡGrid���
		/// </summary>
		private void AfterSceneLoad()
		{
			currentGrid = FindObjectOfType<Grid>();
			digTileMap = GameObject.FindGameObjectWithTag("Dig").GetComponent<Tilemap>();
			wetTileMap = GameObject.FindGameObjectWithTag("Wet").GetComponent<Tilemap>();
			//��ǰ������һ�μ���ʱ
			if (fristLoadSceneDict[SceneManager.GetActiveScene().name])
			{
                EventHandel.CallGenerateObjAtStart();
				fristLoadSceneDict[SceneManager.GetActiveScene().name] = false;
            }
            ReFreshMap();
        }
        /// <summary>
        /// Tile��Ϣ������������
        /// </summary>
        /// <param name="day">����</param>
        /// <param name="season">����</param>
        private void HSInformation(int day, Season season)
        {
            currentSeason = season;
            foreach (var tile in tileDetailsDict)
			{
                //if (tile.Key.EndsWith("SampleScene"))
                //    continue;
                if (tile.Value.DaySinceDig > -1)
                {
                    tile.Value.DaySinceDig++;
                }
                if (tile.Value.DaySinceDig > 4 && tile.Value.SeedID == -1)
                {
                    tile.Value.canDig = true;
                    tile.Value.DaySinceDig = -1;
					tile.Value.DaySeedUP = -1;
				}
                if (tile.Value.SeedID != -1)//&& tile.Value.DaySinceWater > -1
                {
                    tile.Value.DaySeedUP += 1;
                }
                if (tile.Value.DaySinceWater > -1)
                {
                    tile.Value.DaySinceWater = -1;
                }
            }
			ReFreshMap();
		}
        /// <summary>
        /// �������λ�õĳ�������
        /// </summary>
        /// <param name="mousePos">���λ��</param>
        /// <returns></returns>
        public CropBase GetCropBase(Vector2 mousePos)
		{
			Collider2D[] crops = Physics2D.OverlapPointAll(mousePos);
			CropBase currentCrops = null;
			for (int i = 0; i < crops.Length; i++)
			{
				if (crops[i].GetComponent<CropBase>())
				{
					currentCrops = crops[i].GetComponent<CropBase>();
                }
			}
			return currentCrops;
		}
		/// <summary>
		/// ���ع��߷�Χ�ڵ��Ӳ�
		/// </summary>
		/// <param name="tool"></param>
		/// <returns></returns>
		public bool HaveReapableItemsInRadius(Vector3 mouseWorldPos,ItemDetails tool)
		{
			reapItems = new List<ReapItem>();
			Collider2D[] colliders = new Collider2D[20];

			Physics2D.OverlapCircleNonAlloc(mouseWorldPos, tool.itemUseRadius, colliders);

			for (int i = 0; i < colliders.Length; i++)
			{
				if (colliders[i] != null && colliders[i].GetComponent<ReapItem>())
				{
					reapItems.Add(colliders[i].GetComponent<ReapItem>());
				}
			}
			return reapItems.Count > 0;
		}

		/// <summary>
		/// ���ݵ�ͼ��Ϣ�����ֵ�
		/// </summary>
		/// <param name="mapData">��ͼ��Ϣ</param>
		private void InitTileDetailsDict(MapData_SO mapData)
        {
            foreach (TileProperty tileProperty in mapData.tileProperty)
            {
                TileItems tileItems = new TileItems()
                {
                    tilex = tileProperty.tileCoordinate.x,
                    tiley = tileProperty.tileCoordinate.y,
                };
                string key = tileItems.tilex + "X" + tileItems.tiley + "Y" + mapData.sceneName;
                if (GetTileProperty(key) != null)
                {
                    tileItems = GetTileProperty(key);
                }
                switch (tileProperty.gridType)
                {
                    case GridType.Diggable:
                        tileItems.canDig = tileProperty.booltypevalue;
                        break;
                    case GridType.DropItem:
                        tileItems.canDrop = tileProperty.booltypevalue;
                        break;
                    case GridType.PlaceFurniture:
                        tileItems.canPlaceFurniture = tileProperty.booltypevalue;
                        break;
                    case GridType.NPCObstacle:
                        tileItems.canNPCObstance = tileProperty.booltypevalue;
                        break;
                }
                if (GetTileProperty(key) != null)
                {
                    tileDetailsDict[key] = tileItems;
                }
                else
                {
                    tileDetailsDict.Add(key, tileItems);
                }
				UpdateTileDetails(tileItems);
            }

        }
        /// <summary>
        /// �жϵ�ǰ��Tile�Ƿ����ֵ���
        /// </summary>
        /// <param name="Key">��ǰTile</param>
        /// <returns></returns>
        public TileItems GetTileProperty(string Key)
        {
            if (tileDetailsDict.ContainsKey(Key))
            {
                return tileDetailsDict[Key];
            }
            else
                return null;
        }
        /// <summary>
        /// ��������������귵������
        /// </summary>
        /// <param name="mouseGridPos">�����������</param>
        /// <returns></returns>
        public TileItems GetTileItemsFromMousePos(Vector3Int mouseGridPos)
		{
			string key = mouseGridPos.x + "X" + mouseGridPos.y + "Y" + SceneManager.GetActiveScene().name;
			return GetTileProperty(key);
		}
		/// <summary>
		/// ���ÿɲ�����Ƭ
		/// </summary>
		/// <param name="tile"></param>
		private void SetDigTile(TileItems tile)
		{
			if(tile != null)
			{
				Vector3Int pos = new Vector3Int(tile.tilex,tile.tiley,0);
				digTileMap.SetTile(pos, digTile);
			}
		}
		/// <summary>
		/// ���ý�ˮ��Ƭ
		/// </summary>
		/// <param name="tile"></param>
		private void SetWetTile(TileItems tile)
		{
			Vector3Int pos = new Vector3Int(tile.tilex, tile.tiley, 0);
			if (wetTileMap != null)
			{
				wetTileMap.SetTile(pos, wetTile);
			}
		}
		/// <summary>
		/// ������Ƭ��Ϣ
		/// </summary>
		/// <param name="tile">��ǰ��Ƭ��Ϣ</param>
		public void UpdateTileDetails(TileItems tile)
		{
			string key = tile.tilex + "X" + tile.tiley + "Y" + SceneManager.GetActiveScene().name;
			if (SceneManager.GetActiveScene().name == "SampleScene")
				return;
			if (tileDetailsDict.ContainsKey(key))
			{
				tileDetailsDict[key] = tile;
			}
			else
			{
                tileDetailsDict.Add(key, tile);
            }
		}
		/// <summary>
		/// ˢ�µ�ǰ��ͼ
		/// </summary>
		private void ReFreshMap()
		{
			if(digTileMap != null)
			{
				digTileMap.ClearAllTiles();
			}
			if(wetTileMap != null)
			{
				wetTileMap.ClearAllTiles();
			}
			foreach (var crop in FindObjectsOfType<CropBase>())
			{
				Destroy(crop.gameObject);
			}
			DisPlay(SceneManager.GetActiveScene().name);
		}
		/// <summary>
		/// ���»���Tile
		/// </summary>
		/// <param name="sceneName">��ǰ����ĳ�����</param>
		private void DisPlay(string sceneName)
		{
            foreach (var dict in tileDetailsDict)
            {
                var key = dict.Key;
                var value = dict.Value;
                if (key.Contains(sceneName))
                {
                    if (value.DaySinceDig > -1)
                        SetDigTile(value);
                    if (value.DaySinceWater > -1)
                        SetWetTile(value);
                    if (value.SeedID > -1)
                        EventHandel.CallPlantSeedEvent(value.SeedID, value);
                }
            }
        }
		/// <summary>
		/// ���ݳ�������������Χ����ȡ��Χ��ԭ��
		/// </summary>
		/// <param name="sceneName">���볡����</param>
		/// <param name="gridDimensions">��ó�����Χ</param>
		/// <param name="origin">��ó���ԭ��</param>
		/// <returns>�Ƿ��е�ǰ��������Ϣ</returns>
		public bool getGridDimensions(string sceneName,out Vector2Int gridDimensions,out Vector2Int origin)
		{
            gridDimensions = Vector2Int.zero;
            origin = Vector2Int.zero;
            foreach (var mapData in mapDatas)
            {
                if (mapData.sceneName == sceneName)
                {
                    gridDimensions = new Vector2Int(mapData.gridWidth, mapData.gridHeight);
                    origin = new Vector2Int(mapData.originX, mapData.originY);
                    return true;
                }
            }
            return false;
        }

        public SaveData GenerateSaveData()
        {
			SaveData saveData = new SaveData();
			saveData.tileDetailsDict = this.tileDetailsDict;
			saveData.fristLoadSceneDict = this.fristLoadSceneDict;
			return saveData;
        }

        public void RestorData(SaveData saveData)
        {
            this.fristLoadSceneDict = saveData.fristLoadSceneDict;
			this.tileDetailsDict = saveData.tileDetailsDict;
        }
    }
}

