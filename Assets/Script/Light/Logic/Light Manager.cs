using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class LightManager : MonoBehaviour
{
    private LightControl[] sceneLights;
    private Season currentSeason;
    private LightSwitch lightSwitch;
    private float timeDuration = Setting.changeDuration;
    private void OnEnable()
    {
        EventHandel.AfterSceneLoad += AfterSceneLoad;
        EventHandel.GetLightChangeTime += GetLightChangeTime;
        EventHandel.StartNewGame += StartNewGame;
        EventHandel.ChangeLightByWeather += ChangeLightByWeather;
    }
    private void OnDisable()
    {
        EventHandel.AfterSceneLoad -= AfterSceneLoad;
        EventHandel.GetLightChangeTime -= GetLightChangeTime;
        EventHandel.StartNewGame -= StartNewGame;
        EventHandel.ChangeLightByWeather -= ChangeLightByWeather;
    }
    private void AfterSceneLoad()
    {
        sceneLights = FindObjectsOfType<LightControl>();
        foreach (var lightControl in sceneLights)
        {
            lightControl.UpDateCurrentLight(currentSeason, lightSwitch, timeDuration);
        }

        // 检查WeatherManager实时状态，如果正在下雨/雪则应用天气灯光
        var weather = Mor.Weather.WeatherManager.Instance;
        if (weather.Raining)
        {
            foreach (var lightControl in sceneLights)
            {
                lightControl.ChangeLightByWeather(weather.currentRainSeason, LightSwitch.rain);
            }
        }
        else if (weather.Snowing)
        {
            foreach (var lightControl in sceneLights)
            {
                lightControl.ChangeLightByWeather(weather.currentSnowSeason, LightSwitch.snow);
            }
        }
    }
    private void GetLightChangeTime(Season season, LightSwitch lightSwitch, float timeDuration)
    {
        currentSeason = season;
        this.timeDuration = timeDuration;
        if(lightSwitch != this.lightSwitch)
        {
            this.lightSwitch = lightSwitch;
            foreach (var lightControl in sceneLights)
            {
                lightControl.UpDateCurrentLight(currentSeason, lightSwitch, timeDuration);
            }
        }
        
    }
    private void StartNewGame(int index)
    {
        lightSwitch = LightSwitch.moring;
    }
    
    private void ChangeLightByWeather(Season season, LightSwitch currentWeatherValue)
    {
        if (currentWeatherValue == LightSwitch.rain || currentWeatherValue == LightSwitch.snow)
        {
            foreach (var lightControl in sceneLights)
            {
                lightControl.ChangeLightByWeather(season, currentWeatherValue);
            }
        }
        else
        {
            foreach (var lightControl in sceneLights)
            {
                lightControl.UpDateCurrentLight(currentSeason, lightSwitch, timeDuration);
            }
        }
    }



}
