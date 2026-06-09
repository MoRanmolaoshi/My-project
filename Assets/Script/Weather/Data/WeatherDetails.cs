using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Mor.Weather
{
    [System.Serializable]
    public class WeatherDetails
    {
        public Season season;
        public int day;
        public int mounth;
        public int year;
        public bool isRain;
        public bool isSnow;
        public bool noRain;
        public bool noSnow;
    }

}

