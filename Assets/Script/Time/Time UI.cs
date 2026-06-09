using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;

public class TimeUI : MonoBehaviour
{
    [SerializeField] private RectTransform day_Night;
    [SerializeField] private RectTransform timeSlotsParent;
    [SerializeField] private TextMeshProUGUI year_Mounth;
    [SerializeField] private TextMeshProUGUI minute_Hour;
    [SerializeField] private Image seasonImage;
    [SerializeField] private Sprite[] season;

    public List<GameObject> timeSlots = new List<GameObject>();

    private void Awake()
    {
        for (int i = 0; i < timeSlotsParent.childCount; i++)
        {
            timeSlots.Add(timeSlotsParent.GetChild(i).gameObject);
            timeSlots[i].SetActive(false);
        }
    }
    private void OnEnable()
    {
        EventHandel.HDMYSInformation += GetHDMYSInformation;
        EventHandel.HMInformation += GetHMInformation;
    }
    private void OnDisable()
    {
        EventHandel.HDMYSInformation -= GetHDMYSInformation;
        EventHandel.HMInformation -= GetHMInformation;
    }
    private void GetHMInformation(int minute, int hour)
    {
        minute_Hour.text = hour.ToString("00") + "时" + minute.ToString("00") + "分";
        ShowSlots(hour);
        //Debug.Log("111");
    }
    private void GetHDMYSInformation(int hour, int day, int mounth, int year, Season nowseason)
    {
        year_Mounth.text = year.ToString() + "年" + mounth.ToString("00") + "月" + day.ToString("00") + "日";
        seasonImage.sprite = season[(int)nowseason];
        DayNightImageRotate(hour);
        //Debug.Log("222");
    }
    /// <summary>
    /// 显示时间块格子
    /// </summary>
    /// <param name="hour"></param>
    private void ShowSlots(int hour)
    {
        var amount = hour / 4;
        if (amount == 0)
        {
            foreach (var slot in timeSlots)
            {
                slot.SetActive(false);
            }
        }
        else
        {
            for(int i = 0; i < timeSlots.Count; i++)
            {
                if(i < amount)
                {
                    timeSlots[i].SetActive(true);
                }
                else
                {
                    timeSlots[i].SetActive(false);
                }
            }
        }
    }
    private void DayNightImageRotate(int hour)
    {
        if(hour == 7)
        {
            var Angle = new Vector3(0, 0, hour * 15 - 105);
            day_Night.DORotate(Angle, 5f, RotateMode.Fast);
        }
        if(hour == 12 || hour == 18)
        {
            var Angle = new Vector3(0, 0, hour * 15 - 90);
            day_Night.DORotate(Angle, 5f, RotateMode.Fast);
        }
        if(hour == 23)
        {
            var Angle = new Vector3(0, 0, hour * 15 - 75);
            day_Night.DORotate(Angle, 5f, RotateMode.Fast);
        }
    }

}
