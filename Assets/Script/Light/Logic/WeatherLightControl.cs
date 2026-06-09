using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class WeatherLightControl : MonoBehaviour
{
    public WeatherLightData_SO weatherLightData;
    private Light2D light2D;

    private LightControl lightControl;
    private void Awake()
    {
        light2D = GetComponent<Light2D>();
        lightControl = GetComponent<LightControl>();
    }

    public void ChangeLight(Season currentSeason,LightSwitch currentWeather)
    {
        if(currentWeather == LightSwitch.rain || currentWeather == LightSwitch.snow)
        {      
            var currentLight = weatherLightData.GetLightDataByWeatherAndSeason(currentWeather,currentSeason);
            light2D.color = currentLight.color;
            light2D.intensity = currentLight.lightStrenth;
        }
    }
}
