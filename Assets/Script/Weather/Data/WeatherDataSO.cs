using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Mor.Weather
{
    [CreateAssetMenu(menuName = ("Weather/WeatherDataSO"))]
    public class WeatherDataSO : ScriptableObject
    {
        public List<WeatherDetails> WeatherData;
        public WeatherDetails GetWeatherDetails(int day,int mounth,int year,Season season)
        {
            return WeatherData.Find( c=> c.day == day && c.mounth == mounth && c.year == year && c.season == season);
        }
    }

}
