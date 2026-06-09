using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
[RequireComponent(typeof(SpriteRenderer))]
public class ItemFader : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    /// <summary>
    /// »Ö¸´ÑÕÉ«
    /// </summary>
    public void FadeIn()
    {
        Color targetColor = new Color(1, 1, 1, 1);
        spriteRenderer.DOColor(targetColor,Setting.itemFadeDuration);
    }
    /// <summary>
    /// ÑÕÉ«±äÇ³
    /// </summary>
    public void FadeOut()
    {
        Color targetColor = new Color(1, 1, 1, Setting.targetColor);
        spriteRenderer.DOColor(targetColor, Setting.itemFadeDuration);
    }
}
