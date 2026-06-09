using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Events;
namespace Mor.dialogue
{
    [RequireComponent(typeof(NPCMovement))]
    [RequireComponent(typeof(Collider2D))]
    public class DialogueController : MonoBehaviour
    {
        private NPCMovement npcMovement => GetComponent<NPCMovement>();
        public GameObject ui_Sign;
        private InputSystem inputSystem;
        [Header("对话数据")]
        public List<DialogueDataSO> dialogueList;
        public Stack<DialogueData> statements;
        public UnityEvent onFinishEvent;
        public string npcName;
        public int dialogueNumber = 0;
        [Header("可互动判断")]
        public bool intarective;
        public bool canShop;
        [Header("测试用")]
        [SerializeField]private bool isTalking;
        private void Awake()
        {
            statements = new Stack<DialogueData>();
            ui_Sign = transform.GetChild(1).gameObject;
            inputSystem = new InputSystem();
            inputSystem.Enable();
            //InputDialogueData(dialogueList);
        }
        private void OnEnable()
        {
            inputSystem.Player.Talk.started += TalkWithPlayer;
        }
        private void OnDisable()
        {
            inputSystem.Player.Talk.started -= TalkWithPlayer;
        }
        /// <summary>
        /// 与玩家对话
        /// </summary>
        /// <param name="context"></param>
        private void TalkWithPlayer(UnityEngine.InputSystem.InputAction.CallbackContext context)
        {
            if (intarective && !isTalking)
            {
                StartCoroutine(DialogueRoutine());
                dialogueNumber++;
                EventHandel.CallDialogueNumber(npcName,dialogueNumber);
            }
        }

        //private void Start()
        //{
        //    foreach(var statement in statements)
        //    {
        //        Debug.Log(statement.dialogueInformation);
        //    }
        //}
        // private void Update()
        // {
        //     ui_Sign.SetActive(intarective);
        // }
        /// <summary>
        /// 播放对话
        /// </summary>
        /// <returns></returns>
        private IEnumerator DialogueRoutine()
        {
            isTalking = true;
            if(statements.TryPop(out DialogueData result))
            {
                EventHandel.CallDialogueDataEvent(result);
                EventHandel.CallChangeGameState(GameState.Pause);
                yield return new WaitUntil(() => result.isDone);    //等待对话完成
                if(result.missionData != null)
                {
                    EventHandel.CallMissionDataEvent(result.missionData); // 广播 MissionData
                    // 任务状态已改变，清空旧栈并按新条件重新入栈
                    statements.Clear();
                    InputDialogueData(dialogueList);
                }
                isTalking = false;
            }
            else
            {
                EventHandel.CallDialogueDataEvent(null);
                EventHandel.CallChangeGameState(GameState.GamePlay);
                InputDialogueData(dialogueList);
                isTalking = false;
                if(onFinishEvent != null)
                {
                    onFinishEvent.Invoke();
                    intarective = false;
                }
            }
        }
        #region 触发可互动标识
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if(collision.CompareTag("Player"))
            {
                intarective = npcMovement.interactable && !npcMovement.isMoving;
                ui_Sign.SetActive(intarective);
            }
            else
            {
                intarective = false;
            }
        }
        private void OnTriggerExit2D(Collider2D collision)
        {
            intarective = false;
            ui_Sign.SetActive(intarective);
        }
        #endregion
        #region 对话数据输入
        /// <summary>
        ///  检查单条对话是否满足播放条件（任务状态 + 单次播放）
        /// </summary>
        private bool CanPlay(DialogueData data)
        {
            if (data.requiredMission != null &&
                data.requiredMission.missionDetails.missionState != data.requiredMissionState)
                return false;
            if (data.onlyOnce && data.isDone)
                return false;
            return true;
        }

        /// <summary>
        ///  将对话数据入栈，按照从后往前依次入栈，保证对话顺序正确。
        ///  同时检查每条对话的播放条件和单次播放状态。
        /// </summary>
        /// <param name="so">所属的DialogueDataSO（用于closeSOAfterPlayed）</param>
        /// <param name="dialogueDatas">对话</param>
        private void FillDataInStack(DialogueDataSO so, List<DialogueData> dialogueDatas)
        {
            for (int i = dialogueDatas.Count - 1; i >= 0; i--)
            {
                var data = dialogueDatas[i];

                if (!CanPlay(data))
                    continue;

                // 若此条标记为"播放后关闭SO"，关闭所属SO
                if (data.closeSOAfterPlayed)
                    so.isOver = true;

                statements.Push(data);
            }
        }
        /// <summary>
        ///  将对话数据输入到栈中。有行级条件的SO始终处理（在FillDataInStack中逐条过滤），
        ///  无行级条件的SO沿用旧SO级isOver/onlyOnce逻辑。
        /// </summary>
        /// <param name="dialogueDataSOs">对话数据</param>
        private void InputDialogueData(List<DialogueDataSO> dialogueDataSOs)
        {
            // 预扫描：在入栈前先解析所有 nextSOAfterPlayer，提前关闭目标SO（与SO顺序无关）
            foreach (var so in dialogueDataSOs)
            {
                if (so.isOver)
                    continue;
                foreach (var data in so.dialogueDatas)
                {
                    if (data.nextSOAfterPlayer != null && CanPlay(data))
                        data.nextSOAfterPlayer.isOver = true;
                }
            }

            // 正式入栈
            for (int i = dialogueDataSOs.Count - 1; i >= 0; i--)
            {
                var so = dialogueDataSOs[i];
                if (so.isOver)
                    continue;

                // 行级条件（任务状态、行级onlyOnce）在FillDataInStack → CanPlay中逐条过滤
                FillDataInStack(so, so.dialogueDatas);

                // SO级onlyOnce：整个SO只播放一次，入栈后立即标记完成
                if (so.onlyOnce)
                {
                    so.isOver = true;
                }
            }
        }
        #endregion
    }
}
