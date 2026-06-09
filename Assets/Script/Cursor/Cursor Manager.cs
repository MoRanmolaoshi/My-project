using Mor.Crop;
using Mor.Map;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Mor.Inventory;
using UnityEngine.InputSystem;
public class CursorManager : MonoBehaviour
{
    public Sprite None, Tool, Seed ,Item ,Weapon;
    public Sprite currentSprite;
    public Image cursorImage;
    public RectTransform cursorCanvas;
    private Camera mainCamera;
    private Grid currentGrid;
    private Vector3Int gridPosition;
    private Vector3 worldPosition;
    private bool isEnable;
    private bool cursorPositionValid;
    private ItemDetails currentItemDetails;
    public Transform playerTransform;
    public InputSystem inputSystem;
    public Image BuildeImage;
    public bool bagIsOpen;
    private void Awake()
    {
        inputSystem = new InputSystem();
    }
    private void Start()
    {
        cursorCanvas = GameObject.FindGameObjectWithTag("Cursor Canvas").GetComponent<RectTransform>(); 
        cursorImage = cursorCanvas.GetChild(0).GetComponent<Image>();
        BuildeImage = cursorCanvas.GetChild(1).GetComponent<Image>();
        currentSprite = None;
        mainCamera = Camera.main;
    }
    private void OnEnable()
    {
        inputSystem.Enable();
        EventHandel.OnSelectSlot += OnSelectSlot;
        EventHandel.BeforeSceneUnLoad += BeforeSceneUnLoad;
        EventHandel.AfterSceneLoad += AfterSceneLoad;
        EventHandel.BagIsOpen += BagISOpen;
        inputSystem.Player.Click.started += OnBottonClick;

    }

    private void OnDisable()
    {
        inputSystem.Disable();
        EventHandel.OnSelectSlot -= OnSelectSlot;
        EventHandel.BeforeSceneUnLoad -= BeforeSceneUnLoad;
        EventHandel.AfterSceneLoad -= AfterSceneLoad;
        EventHandel.BagIsOpen -= BagISOpen;
        inputSystem.Player.Click.started -= OnBottonClick;
    }
   
    private void Update()
    {
        if (cursorImage != null)
            cursorImage.transform.position = Input.mousePosition;
        if (!InteractWithUI() && isEnable)
        {
            SetCursorImage(currentSprite);
            CheckCursorPosition();
        }
        else
        {
            SetCursorImage(None);
            //BuildeImage.gameObject.SetActive(false);
        }
    }
    private void BeforeSceneUnLoad()
    {
        isEnable = false;
    }
    private void AfterSceneLoad()
    {
        StartCoroutine(FindGridDelay());
    }

    private void BagISOpen(bool isOpen)
    {
        bagIsOpen = isOpen;
    }

    private IEnumerator FindGridDelay()
    {
        yield return null; 
        currentGrid = FindObjectOfType<Grid>();
        if (currentGrid == null)
            Debug.LogError("��ǰ����δ�ҵ� Grid ���");
    }
    /// <summary>
    /// ������󴫵��������Ϣ
    /// </summary>
    /// <param name="context"></param>
    private void OnBottonClick(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if(cursorPositionValid)
        {
            EventHandel.CallMouseClickEvent(worldPosition, currentItemDetails);
        }
    }

    /// <summary>
    /// ��ȡѡ����Ʒ����Ϣ��ȷ�����ָ������
    /// </summary>
    /// <param name="item">ѡ�е���Ʒ��Ϣ</param>
    /// <param name="isSelect">��Ʒ�Ƿ�ѡ��</param>
    private void OnSelectSlot(ItemDetails item, bool isSelect)
    {
        if (!isSelect)
        {
            currentSprite = None;
            currentItemDetails = null;
            isEnable = false;
            BuildeImage.gameObject.SetActive(false);
        }
        else
        {
            currentItemDetails = item;
            //�л�ָ������
            currentSprite = item.itemType switch
            {
                ItemType.Seed => Seed,
                ItemType.BreakTool => Tool,
                ItemType.CollectTool => Tool,
                ItemType.HoeTool => Tool,
                ItemType.WaterTool => Tool,
                ItemType.ChopTool => Tool,
                ItemType.Commodity => Item,
                ItemType.Weapon => Weapon,
                _ => None
            };
            isEnable = true;
            if(item.itemType == ItemType.Furniture && !bagIsOpen)
            {
                BuildeImage.sprite = item.itemOnWorldSprite;
                BuildeImage.SetNativeSize();
                BuildeImage.gameObject.SetActive(true);
            }
            else
            {
                BuildeImage.gameObject.SetActive(false);
            }
        }
    }
    #region ���������ʽ
    /// <summary>
    /// ����ָ��ͼƬ
    /// </summary>
    /// <param name="sprite">��ǰ���͵�ͼƬ</param>
    private void SetCursorImage(Sprite sprite)
    {
        cursorImage.sprite = sprite;
        cursorImage.color = new Color(1, 1, 1, 1);
    }
    /// <summary>
    /// ����������
    /// </summary>
    private void SetCursorValid()
    {
        cursorPositionValid = true;
        cursorImage.color = new Color(1, 1, 1, 1);
        BuildeImage.color = new Color(1, 1, 1, 0.5f);
    }
    /// <summary>
    /// ������겻����
    /// </summary>
    private void SetCursorInValid()
    {
        cursorPositionValid = false;
        cursorImage.color = new Color(1, 0, 0,0.5f);
        BuildeImage.color = new Color(1, 0, 0, 0.8f);
    }
    #endregion
    /// <summary>
    /// �������ڳ����е�����
    /// </summary>
    private void CheckCursorPosition()
    {
        worldPosition = mainCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x,Input.mousePosition.y,-mainCamera.transform.position.z));
        gridPosition = currentGrid.WorldToCell(worldPosition);

        BuildeImage.rectTransform.position = Input.mousePosition;

        float playerToMouseDistanceX = Mathf.Abs(playerTransform.position.x - worldPosition.x);
        float playerToMouseDistanceY = Mathf.Abs(playerTransform.position.y - worldPosition.y);

        if (playerToMouseDistanceX > currentItemDetails.itemUseRadius || playerToMouseDistanceY > currentItemDetails.itemUseRadius)
        {
            SetCursorInValid();
            return;
        }
        TileItems currentTile = MapManager.Instance.GetTileItemsFromMousePos(gridPosition);
        CropBase cropBase = MapManager.Instance.GetCropBase(worldPosition);
        if (currentTile != null)
        {
            CropItems cropItems = CropManager.Instance.GetCropItems(currentTile.SeedID);
            switch (currentItemDetails.itemType)
            {
                case ItemType.Seed:
                    if (currentTile.DaySinceDig > -1 && currentTile.SeedID == -1) SetCursorValid(); else SetCursorInValid();
                    break;
                case ItemType.Commodity:
                    if (currentItemDetails.canDropped && currentTile.canDrop) SetCursorValid();else SetCursorInValid();
                    break;
                case ItemType.HoeTool:
                    if (currentTile.canDig) SetCursorValid(); else SetCursorInValid();
                    break;
                case ItemType.WaterTool:
                    if (currentTile.DaySinceDig > -1 && currentTile.DaySinceWater == -1) SetCursorValid(); else SetCursorInValid();
                    break;
                case ItemType.CollectTool:
                    //if(cropItems.CheckToolAveliable(currentItemDetails))
                    if (cropItems != null && currentTile.DaySeedUP >= cropItems.totalGrowthDays) SetCursorValid(); else SetCursorInValid();
                    break;
                case ItemType.ChopTool:
                case ItemType.BreakTool:
                    if(cropBase != null)
                    {
                        if(cropBase.canHarvest && cropItems != null && cropItems.CheckToolAveliable(currentItemDetails)) SetCursorValid(); else SetCursorInValid();
                    }
                    else
                    {
                        SetCursorInValid();
                    }
                    break;
                case ItemType.ReapTool:
                    if(MapManager.Instance.HaveReapableItemsInRadius(worldPosition,currentItemDetails)) SetCursorValid(); else SetCursorInValid();
                    break;
                case ItemType.Furniture:
                    BluePrint currentBluePrint = Inventorymanager.Instance.BluePrintData.GetBluePrintFromID(currentItemDetails.itemID);
                    if(currentTile.canPlaceFurniture && !HaveFurniture(currentBluePrint))
                    {
                        if(Inventorymanager.Instance.CheckHaveEnoughAmount(currentItemDetails.itemID))
                        {
                            SetCursorValid();
                        }
                    }
                    else SetCursorInValid();
                    break;
                case ItemType.Weapon:
                    SetCursorValid();
                    break;
            }
        }
        else
        {
            SetCursorInValid();
        }
    }
    private bool HaveFurniture(BluePrint bluePrint)
    {
        var point = worldPosition;
        var size = bluePrint.prefab.GetComponent<BoxCollider2D>().size;
        var ortherCollider = Physics2D.OverlapBox(point, size, 0);
        if(ortherCollider == null) 
            return false;
        if (ortherCollider.GetComponent<Furniture>())
        {
            return true;
        }
        else return false;
    }
    /// <summary>
    /// ����Ƿ���UI����ײ
    /// </summary>
    /// <returns></returns>
    private bool InteractWithUI()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return true;
        }
        return false;
    }
}
