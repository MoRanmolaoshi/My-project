using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace  Mor.Weather
{
    public class WeatherManager : Singleton<WeatherManager>
    {
        public GameObject Rain;
        public GameObject Snow;
        [Header("天气控制")]
        public bool Raining;
        public bool Snowing;
        [Header("天气数据")]
        public WeatherDataSO weatherDataSO;
        private WeatherDetails currentWeatherDetails;
        [Header("天气记录")]
        private int lastRainDay;
        private int lastSnowDay;
        private float rainProbability = 0.2f;
        private float snowProbability = 0.3f;
        [Header("场景记录")]
        public string currentScene;
        public List<string> notShowWeatherScene;
        [Header("临时数据")]
        public Season currentRainSeason;
        public Season currentSnowSeason;
        private bool hideWeatherEffects;
        private void OnEnable()
        {
            EventHandel.AfterSceneLoad += AfterSceneLoad;
            EventHandel.HDMYSInformation += GetGameDataInforimation;
            EventHandel.SceneChange += SceneChange;
        }
        private void OnDisable()
        {
            EventHandel.AfterSceneLoad -= AfterSceneLoad;
            EventHandel.HDMYSInformation -= GetGameDataInforimation;
            EventHandel.SceneChange -= SceneChange;
        }
        private void Update()
        {
            if(Rain!=null)
            {
                Rain.gameObject.SetActive(Raining && !hideWeatherEffects);
            }
            if(Snow != null)
            {
                Snow.gameObject.SetActive(Snowing && !hideWeatherEffects);
            }
        }
        /// <summary>
        /// 场景切换获得目标场景名称
        /// </summary>
        /// <param name="sceneToGO">目标场景名称</param>
        /// <param name="vector"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void SceneChange(string sceneToGO, Vector3 vector)
        {
            currentScene = sceneToGO;

            // 检查目标场景是否在隐藏天气特效的列表中
            hideWeatherEffects = false;
            if(notShowWeatherScene.Count > 0)
            {
                foreach(var notWeScene in notShowWeatherScene)
                {
                    if(notWeScene == currentScene)
                    {
                        hideWeatherEffects = true;
                        break;
                    }
                }
            }

            // 根据场景控制特效显示/隐藏，音效不受影响继续播放
            if(Raining || Snowing)
            {
                if(hideWeatherEffects)
                {
                    // 关闭视觉特效，音效继续播放
                    if(Rain != null)
                        Rain.gameObject.SetActive(false);
                    if(Snow != null)
                        Snow.gameObject.SetActive(false);
                }
                else
                {
                    // 场景不在列表中，重新显示特效
                    if(Rain != null)
                        Rain.gameObject.SetActive(Raining);
                    if(Snow != null)
                        Snow.gameObject.SetActive(Snowing);
                }
            }
        }
        private void AfterSceneLoad()
        {
            //Rain = GameObject.FindWithTag("Rain");
            Rain.gameObject.SetActive(Raining && !hideWeatherEffects);
            Snow.gameObject.SetActive(Snowing && !hideWeatherEffects);
            //天气切换 -> 灯光切换
            if(Raining)
            {
                EventHandel.CallChangeLightByWeather(currentRainSeason,LightSwitch.rain);
            }
            else if(Snowing)
            {
                EventHandel.CallChangeLightByWeather(currentSnowSeason,LightSwitch.snow);
            }
            EventHandel.CallChangeAudioByWeather(GetWeather());
        }
        /// <summary>
        /// 获取游戏时间,控制当日天气
        /// </summary>
        /// <param name="hour">小时</param>
        /// <param name="day">天数</param>
        /// <param name="mounth">月份</param>
        /// <param name="year">年份</param>
        /// <param name="season">季节</param>
        private void GetGameDataInforimation(int hour, int day, int mounth, int year, Season season)
        {
            currentWeatherDetails = weatherDataSO.GetWeatherDetails(day,mounth,year,season);
            if(currentWeatherDetails != null)
            {
                Raining = currentWeatherDetails.isRain && season != Season.冬季;
                Snowing = currentWeatherDetails.isSnow && season == Season.冬季;
                if(Raining)
                {
                    lastRainDay = day;
                    rainProbability = 0.2f;
                    currentRainSeason = season;
                    EventHandel.CallChangeLightByWeather(currentRainSeason,LightSwitch.rain);
                    EventHandel.CallChangeAudioByWeather(GetWeather());
                    return;
                }
                if(Snowing)
                {
                    lastSnowDay = day;
                    snowProbability = 0.2f;
                    currentSnowSeason = season;
                    EventHandel.CallChangeLightByWeather(currentSnowSeason,LightSwitch.snow);
                    EventHandel.CallChangeAudioByWeather(GetWeather());
                    return;
                }
                if(currentWeatherDetails.noRain)
                {
                    Raining = false;
                    EventHandel.CallChangeAudioByWeather(GetWeather());
                    MakeSureTodayWeather(day,season);
                    return;
                }
                if(currentWeatherDetails.noSnow)
                {
                    Snowing = false;
                    EventHandel.CallChangeAudioByWeather(GetWeather());
                    MakeSureTodayWeather(day,season);
                    return;
                }
            }
            else 
            {
                MakeSureTodayWeather(day,season);
                float rainRandomValue = (float)(UnityEngine.Random.Range(2,11) * 0.1);
                float snowRandomValue = (float)(UnityEngine.Random.Range(3,11) * 0.1);
                if(rainProbability >= rainRandomValue && season != Season.冬季)
                {
                    Raining = true;
                    rainProbability = 0.2f;
                    currentRainSeason = season;
                    EventHandel.CallChangeLightByWeather(currentRainSeason,LightSwitch.rain);
                    EventHandel.CallChangeAudioByWeather(GetWeather());
                }
                else
                {
                    Raining = false;
                }
                if(snowProbability >= snowRandomValue && season == Season.冬季)
                {
                    Snowing = true;
                    snowProbability = 0.3f;
                    currentSnowSeason = season;
                    EventHandel.CallChangeLightByWeather(currentSnowSeason,LightSwitch.snow);
                    EventHandel.CallChangeAudioByWeather(GetWeather());
                }
                else
                {
                    Snowing = false;
                }
                EventHandel.CallChangeAudioByWeather(GetWeather());
            }
            Rain.gameObject.SetActive(Raining && !hideWeatherEffects);
            Snow.gameObject.SetActive(Snowing && !hideWeatherEffects);
        }
        /// <summary>
        /// 修改下雨/雪的概率，随未下雨/雪的天数增加，最多加到90%
        /// </summary>
        /// <param name="today">当天的日期</param>
        /// <param name="currentSeason">当天的季节</param>
        private void MakeSureTodayWeather(int today,Season currentSeason)
        {
            if(rainProbability <= 0.9f && currentSeason != Season.冬季)
            {
                if(today - lastRainDay > 3)
                {
                    rainProbability += 0.1f;
                }
            }
            if(snowProbability <= 0.9f && currentSeason == Season.冬季)
            {
                if(today - lastSnowDay > 3)
                {
                    snowProbability +=  0.1f;
                }
            }
        }
        private Weathers GetWeather()
        {
            if(Raining)
            {
                return Weathers.rain;
            }
            else if(Snowing)
            {
                return Weathers.snow;
            }
            else
                return Weathers.sun;
        }
    }
}

