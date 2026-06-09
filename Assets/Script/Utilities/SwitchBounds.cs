using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
public class SwitchBounds : MonoBehaviour
{
    private void OnEnable()
    {
        EventHandel.AfterSceneLoad += SwitchConfinerShape;
        EventHandel.PositionChange += PositionChange;
    }

    private void OnDisable()
    {
        EventHandel.AfterSceneLoad -= SwitchConfinerShape;
        EventHandel.PositionChange -= PositionChange;
    }
    private void PositionChange(Vector3 targetPosition)
    {
        transform.position = new Vector3(targetPosition.x, targetPosition.y, -10);
    }

    private void SwitchConfinerShape()
    {
        PolygonCollider2D collider2D = GameObject.FindWithTag("Bounds").GetComponent<PolygonCollider2D>();

        CinemachineConfiner confiner = GetComponent<CinemachineConfiner>();

        confiner.m_BoundingShape2D = collider2D;
        //ÇÐ»»³¡¾°ºóÇå³ý»º´æ
        confiner.InvalidatePathCache();
    }
}
