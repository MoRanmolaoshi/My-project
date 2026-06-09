using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using DG.Tweening;
public class LightControl : MonoBehaviour
{
    [Header("灯光数据")]
    public LightData_SO LightData;
    public WeatherLightData_SO weatherLightData;
    public Light2D currentLight;
    [Header("临时信息存储")]
    private LightData currentLightData;
    private LightSwitch currentLightSwitch;
    private void Awake()
    {
        currentLight = GetComponent<Light2D>();
    }
    
    public void UpDateCurrentLight(Season season,LightSwitch lightSwitch,float timeDuration)
    {
        if(lightSwitch == LightSwitch.moring || lightSwitch == LightSwitch.night)
        {
            currentLightData = LightData.GetLightData(season, lightSwitch);
            currentLight.DOKill();
            if (timeDuration < Setting.changeDuration)
            {
                var colorOffset = (currentLightData.color - currentLight.color) * timeDuration / Setting.changeDuration;
                currentLight.color += colorOffset;
                DOTween.To(() => currentLight.color, c => currentLight.color = c, currentLightData.color, Setting.changeDuration - timeDuration);
                DOTween.To(() => currentLight.intensity,i=>currentLight.intensity = i, currentLightData.Strength,Setting.changeDuration - timeDuration);
            }
            else if(timeDuration >= Setting.changeDuration)
            {
                currentLight.color = currentLightData.color;
                currentLight.intensity = currentLightData.Strength;
            }
        }
        
    }
    public void ChangeLightByWeather(Season currentSeason, LightSwitch currentWeather)
    {
        if (weatherLightData == null) return;

        var lightData = weatherLightData.GetLightDataByWeatherAndSeason(currentWeather, currentSeason);
        if (lightData != null)
        {
            currentLight.color = lightData.color;
            currentLight.intensity = lightData.lightStrenth;
        }
    }
}
