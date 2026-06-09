using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MenuBotton : MonoBehaviour
{
    public GameObject menuBackground;
    public GameObject parentMenu;

    public void SetMenuVisiable()
    {
        parentMenu.transform.SetParent(menuBackground.transform);
        parentMenu.transform.SetAsLastSibling();
    }
    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Game Exit");
    }
}
