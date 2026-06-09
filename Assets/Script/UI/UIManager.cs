using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private GameObject menuCanvas;
    public GameObject menuPrefab;
    public Button settingButton;
    public GameObject settingPanle;
    public Slider volumeSlider;
    public GameObject MiniMap;
    private void Awake()
    {
        settingButton.onClick.AddListener(TogglePausePanle);
        //volumeSlider.onValueChanged.AddListener(AudioManager.Instance.ChangeMusicAudio);
    }
    private void OnEnable()
    {
        EventHandel.AfterSceneLoad += AfterSceneLoad;
        EventHandel.BeforeSceneUnLoad += BeforeSceneUnLoad;
    }

    private void OnDisable()
    {
        EventHandel.AfterSceneLoad -= AfterSceneLoad;
        EventHandel.BeforeSceneUnLoad -= BeforeSceneUnLoad;
    }

    private void Start()
    {
        menuCanvas = GameObject.FindGameObjectWithTag("Menu Canvas");
        var menuPanle = Instantiate(menuPrefab, menuCanvas.transform);
    }
    private void AfterSceneLoad()
    {
        MiniMap.SetActive(true);
        if (menuCanvas != null && menuCanvas.transform.childCount > 0)
        {
            Destroy(menuCanvas.transform.GetChild(0).gameObject);
        }
    }
    private void BeforeSceneUnLoad()
    {
        MiniMap.SetActive(false);
    }
    private void TogglePausePanle()
    {
        bool isOpne = settingPanle.activeInHierarchy;
        if (isOpne)
        {
            settingPanle.SetActive(false);
            Time.timeScale = 1;
        }
        else
        {
            System.GC.Collect();
            settingPanle.SetActive(true);
            Time.timeScale = 0;
        }
    }
    public void ReturnMenu()
    {
        Time.timeScale = 1;
        StartCoroutine(BackToMenu());
    }
    private IEnumerator BackToMenu()
    {
        settingPanle.SetActive(false);
        EventHandel.CallEndGame();
        yield return new WaitForSeconds(1f);
        Instantiate(menuPrefab, menuCanvas.transform);
    }
}
