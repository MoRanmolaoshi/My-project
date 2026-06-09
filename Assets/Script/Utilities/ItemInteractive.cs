using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
public class ItemInteractive : MonoBehaviour
{
    private bool isAnimating;

    private Transform playerTransform => FindObjectOfType<Player>().transform;

    private WaitForSeconds waitTime = new WaitForSeconds(0.04f);
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isAnimating)
        {
            //向右摆动
            if (playerTransform.position.x < transform.position.x)
            {
                StartCoroutine(RotateRight());
            }
            else            //向左摆动
            {
                StartCoroutine(RotateLeft());
            }
            EventHandel.CallGetAudioDetailsBbySoundName(SoundName.Rustle);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!isAnimating)
        {
            //向左摆动
            if (playerTransform.position.x < transform.position.x)
            {
                StartCoroutine(RotateLeft());
            }
            else            //向右摆动
            {
                StartCoroutine(RotateRight());
            }
            EventHandel.CallGetAudioDetailsBbySoundName(SoundName.Rustle);
        }
    }

    private IEnumerator RotateLeft()
    {
        isAnimating = true;
        for (int i = 0; i < 4; i++)
        {
            transform.GetChild(0).Rotate(0, 0, 2);
            yield return waitTime;
        }
        for (int i = 0; i < 5; i++)
        {
            transform.GetChild(0).Rotate(0, 0, -2);
            yield return waitTime;
        }
        transform.GetChild(0).Rotate(0, 0, 2);
        yield return waitTime;
        isAnimating = false;
    }
    private IEnumerator RotateRight()
    {
        isAnimating = true;
        for (int i = 0; i < 4; i++)
        {
            transform.GetChild(0).Rotate(0, 0, -2);
            yield return waitTime;
        }
        for (int i = 0; i < 5; i++)
        {
            transform.GetChild(0).Rotate(0, 0, 2);
            yield return waitTime;
        }
        transform.GetChild(0).Rotate(0, 0, -2);
        yield return waitTime;
        isAnimating = false;
    }
}
