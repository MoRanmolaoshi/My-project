using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Light/WeatherLightData")]
public class WeatherLightData_SO:ScriptableObject
{
    public List<WeatherLightData> WeatherLightData;
    public WeatherLightData GetLightDataByWeatherAndSeason(LightSwitch currentWeather,Season currentSeason)
    {
        return WeatherLightData.Find(l => l.weather == currentWeather && l.season == currentSeason);
    }
}
[System.Serializable]
public class WeatherLightData
{
    public LightSwitch weather;
    public Season season;
    public float lightStrenth;
    public Color color;

}