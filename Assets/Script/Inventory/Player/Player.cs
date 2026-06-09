using Mor.Save;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class Player : MonoBehaviour,ISavable
{
    public float Speed;
    private Vector2 InputDirection;
    public InputSystem inputSystem;
    private Rigidbody2D rb;
    public SpriteRenderer holdItemSprite;
    [Header("人物属性")]
    private Animator[] animators;
    private bool isMoveing;
    private float inputX;
    private float inputY;
    private float mouseX;
    private float mouseY;
    private Vector2 currentInputDirection;
    private bool isWalking;
    private bool isTransform;
    public bool useTool;

    public string Guid => GetComponent<DataGuid>().guid;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        inputSystem = new InputSystem();
        inputSystem.Disable();
        animators = GetComponentsInChildren<Animator>();
    }
    private void Start()
    {
        ISavable iSavable = this;
        iSavable.RegistSavable();
        InputDirection.x = 0;
        InputDirection.y = -1;
    }
    private void OnEnable()
    {
        inputSystem.Enable();
        inputSystem.Player.Walk.performed += Walk;
        inputSystem.Player.Walk.canceled += StopWalk;
        EventHandel.AfterSceneLoad += AfterSceneLoad;
        EventHandel.BeforeSceneUnLoad += BeforeSceneUnLoad;
        EventHandel.PositionChange += PositionChange;
        EventHandel.MouseClickEvent += MouseClickEvent;
        EventHandel.ChangeGameState += ChangeGameState;
        EventHandel.StartNewGame += StartNewGame;
        EventHandel.EndGame += EndGame;
    }
    private void OnDisable()
    {
        inputSystem.Disable();
        inputSystem.Player.Walk.performed -= Walk;
        inputSystem.Player.Walk.canceled -= StopWalk;
        EventHandel.AfterSceneLoad -= AfterSceneLoad;
        EventHandel.BeforeSceneUnLoad -= BeforeSceneUnLoad;
        EventHandel.PositionChange -= PositionChange;
        EventHandel.MouseClickEvent -= MouseClickEvent;
        EventHandel.ChangeGameState -= ChangeGameState;
        EventHandel.StartNewGame -= StartNewGame;
        EventHandel.EndGame -= EndGame;
    }
    private void Update()
    {
        if (!isTransform) 
        {
            InputDirection = inputSystem.Player.Move.ReadValue<Vector2>();
        }
        else
        {
            isMoveing = false;
            rb.velocity = Vector3.zero;
        }
        PlayerAnimation();
        if(inputY > 0)
        {
            holdItemSprite.sortingOrder = -1;
        }
        else
        {
            holdItemSprite.sortingOrder = 2;
        }
    }

    private void EndGame()
    {
        inputSystem.Disable();
    }
    private void StartNewGame(int index)
    {
        inputSystem.Enable();
        transform.position = Setting.startPos;
    }

    private void ChangeGameState(GameState gamestate)
    {
        switch (gamestate)
        {
            case GameState.GamePlay:
                inputSystem.Enable();
                break;
            case GameState.Pause:
                inputSystem.Disable();
                rb.velocity = Vector3.zero;
                isMoveing = false;
                break;
        }
    }
    private void MouseClickEvent(Vector3 mouseWorldPos, ItemDetails itemDetails)
    {
        if(useTool)
        {
            return;
        }
        if (itemDetails.itemType != ItemType.Commodity && itemDetails.itemType != ItemType.Furniture && itemDetails.itemType != ItemType.Seed)
        {
            mouseX = mouseWorldPos.x - transform.position.x;
            mouseY = mouseWorldPos.y - (transform.position.y + 0.85f);
            if (Mathf.Abs(mouseX) > Mathf.Abs(mouseY))
            {
                mouseY = 0;
            }
            else
            {
                mouseX = 0;
            }
            StartCoroutine(UseToolRoutine(mouseWorldPos, itemDetails));
        }
        else
        {
            EventHandel.CallExecuteActionAfterAnimation(mouseWorldPos, itemDetails);
        }
    }
    private IEnumerator UseToolRoutine(Vector3 mouseWorldPos, ItemDetails itemDetails)
    {
        useTool = true;
        yield return null;
        foreach (var anim in animators)
        {
            anim.SetTrigger("use Tool");
            anim.SetFloat("InputX", mouseX);
            anim.SetFloat("InputY", mouseY);
        }
        yield return 0.45f;
        EventHandel.CallExecuteActionAfterAnimation(mouseWorldPos, itemDetails);
        yield return 0.25f;
        useTool = false;
    }
    private void PositionChange(Vector3 targetPosition)
    {
        rb.GetComponent<Transform>().position = targetPosition;
    }

    private void BeforeSceneUnLoad()
    {
        isTransform = true;
        inputSystem.Disable();
    }

    private void AfterSceneLoad()
    {
        isTransform = false;
        inputSystem.Enable();
    }

    private void Walk(InputAction.CallbackContext context)
    {
        isWalking = true;
    }
    private void StopWalk(InputAction.CallbackContext context)
    {
        isWalking = false;
    }

    private void FixedUpdate()
    {
        if(!isTransform && !useTool)
        {
            Move();
        }
        else
        {
            rb.velocity = Vector2.zero;
        }
        if (isMoveing)
        {
            inputX = currentInputDirection.x;
            inputY = currentInputDirection.y;
        }
    }
    private void Move()
    {
        if (isTransform || useTool)
        {
            return;
        }
        currentInputDirection = isWalking ? new Vector2(InputDirection.x/2, InputDirection.y/2) : new Vector2(InputDirection.x,InputDirection.y);
        rb.velocity = new Vector2(currentInputDirection.x * Speed, currentInputDirection.y * Speed);
        isMoveing = InputDirection != new Vector2(0, 0);
    }

    private void PlayerAnimation()
    {
        foreach(var anim in animators)
        {
            anim.SetBool("IsMoveing", isMoveing);
            anim.SetFloat("mouseX",mouseX);
            anim.SetFloat("mouseY",mouseY);
            if (isMoveing)
            {
                anim.SetFloat("InputX", inputX);
                anim.SetFloat("InputY", inputY);
            }
        }
    }

    public SaveData GenerateSaveData()
    {
        SaveData saveData = new SaveData();
        saveData.sceneCharacterPos.Add(this.name, new SerializableVector3(transform.position));
        return saveData;
    }

    public void RestorData(SaveData saveData)
    {
        transform.position = saveData.sceneCharacterPos[this.name].ToVector3();
    }
}