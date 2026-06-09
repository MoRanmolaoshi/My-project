using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Mor.dialogue
{
    public class DialogueUI : MonoBehaviour
    {
        public GameObject Dialogue;
        public Text dialogueText;
        public Image leftCharecter, rightCharecter;
        public TextMeshProUGUI leftName, rightName;
        public GameObject continueDialogue;
        private void Awake()
        {
            continueDialogue.SetActive(false);
        }
        private void OnEnable()
        {
            EventHandel.DialogueDataEvent += DialogueDataEvent;
        }
        private void OnDisable()
        {
            EventHandel.DialogueDataEvent -= DialogueDataEvent;
        }

        private void DialogueDataEvent(DialogueData piece)
        {
            StartCoroutine(ShowDialogue(piece));
        }
        private IEnumerator ShowDialogue(DialogueData piece)
        {
            if (piece != null)
            {
                if (dialogueText != null)
                {
                    yield return dialogueText.DOText("",0.1f).WaitForCompletion();
                }
                piece.isDone = false;
                continueDialogue.SetActive(false);
                Dialogue.SetActive(true);
                if (piece.charecterName != string.Empty)
                {
                    if (piece.onLeft)
                    {
                        leftCharecter.gameObject.SetActive(true);
                        rightCharecter.gameObject.SetActive(false);
                        leftCharecter.sprite = piece.headImage;
                        leftName.text = piece.charecterName;
                    }
                    else
                    {
                        leftCharecter.gameObject.SetActive(false);
                        rightCharecter.gameObject.SetActive(true);
                        rightCharecter.sprite = piece.headImage;
                        rightName.text = piece.charecterName;
                    }
                }
                else
                {
                    leftCharecter.gameObject.SetActive(false);
                    rightCharecter.gameObject.SetActive(false);
                    leftName.gameObject.SetActive(false);
                    rightName.gameObject.SetActive(false);
                }
                yield return dialogueText.DOText(piece.dialogueInformation, 0.5f).WaitForCompletion();
                piece.isDone = true;
                if (piece.isDone && piece.hasToPause)
                {
                    continueDialogue.SetActive(true);
                }
            }
            else
            {
                Dialogue.SetActive(false);
                yield break;
            }
        }
    }
}
