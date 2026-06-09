using Mor.Save;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : Singleton<TimeManager>,ISavable
{
    public int gameSecond, gameMinute, gameHour, gameDay, gameMounth, gameYear;
    public Season gameSeason = Season.春季;
    public int mounthInSeason = 1;
    public bool gameTimeClock;
    public float timeTik;
    public float timeDuration;
    public TimeSpan TimeSpan => new TimeSpan(gameHour, gameMinute, gameSecond);

    public string Guid => GetComponent<DataGuid>().guid;
    private void Start()
    {
        //EventHandel.CallHDMYSInformation(gameHour, gameDay, gameMounth, gameYear, gameSeason);
        //EventHandel.CallHMInformation(gameMinute, gameHour);
        //EventHandel.CallGetLightChangeTime(gameSeason, GetLightSwitch(), timeDuration);
        ISavable isavable = this;
        isavable.RegistSavable();
        gameTimeClock = true;
    }
    private void OnEnable()
    {
        EventHandel.AfterSceneLoad += AfterSceneLoad;
        EventHandel.BeforeSceneUnLoad += BeforeSceneUnLoad;
        EventHandel.ChangeGameState += ChangeGameState;
        EventHandel.StartNewGame += StartNewGame;
        EventHandel.EndGame += EndGame;
    }

    private void EndGame()
    {
        gameTimeClock = true;
    }

    private void StartNewGame(int index)
    {
        NewTiem();
        gameTimeClock = false;
    }

    private void ChangeGameState(GameState gameState)
    {
        gameTimeClock = gameState == GameState.Pause;
    }

    private void OnDisable()
    {
        EventHandel.AfterSceneLoad -= AfterSceneLoad;
        EventHandel.BeforeSceneUnLoad -= BeforeSceneUnLoad;
        EventHandel.ChangeGameState -= ChangeGameState;
        EventHandel.StartNewGame -= StartNewGame;
        EventHandel.EndGame -= EndGame;
    }
    private void Update()
    {
        if (!gameTimeClock)
        {
            timeTik += Time.deltaTime;
            if(timeTik > Setting.secondFlow)
            {
                timeTik -= Setting.secondFlow;
                gameSecond++;
                UpdateGameTime();
            }
        }
        if(Input.GetKeyDown(KeyCode.F))
        {
            gameDay += 1;
            EventHandel.CallHDMYSInformation(gameHour, gameDay, gameMounth, gameYear, gameSeason);
            EventHandel.CallHSInforamtion(gameDay, gameSeason);
        }
        if( Input.GetKeyDown(KeyCode.G))
        {
            gameMinute += 59;
            EventHandel.CallHMInformation(gameMinute, gameHour);
            EventHandel.CallMHDSInformation(gameMinute, gameHour, gameDay, gameSeason);
        }
    }
    private void AfterSceneLoad()
    {
        gameTimeClock = false;
        EventHandel.CallHDMYSInformation(gameHour, gameDay, gameMounth, gameYear, gameSeason);
        EventHandel.CallHMInformation(gameMinute, gameHour);
        EventHandel.CallGetLightChangeTime(gameSeason, GetLightSwitch(), timeDuration);
    }
    private void BeforeSceneUnLoad()
    {
        gameTimeClock = true;
    }
    private void NewTiem()
    {
        gameSecond = 0;
        gameMinute = 0;
        gameHour = 7;
        gameDay = 1;
        gameMounth = 1;
        gameYear = 1;
    }
    private void UpdateGameTime()
    {
        if(gameSecond > Setting.secondMax)
        {
            gameMinute++;
            gameSecond = 0;
            if(gameMinute > Setting.minuteMax)
            {
                gameHour++;
                gameMinute = 0;
                if(gameHour > Setting.hourMax)
                {
                    gameDay++;
                    gameHour = 0;
                    if(gameDay > Setting.dayMax)
                    {
                        gameMounth++;
                        gameDay = 1;
                        
                        if(gameMounth > mounthInSeason)
                        {
                            int SeasonAmount = (int)gameSeason;
                            SeasonAmount++;
                            gameSeason = (Season)SeasonAmount;
                            if(SeasonAmount > 4)
                            {
                                gameYear++;
                                if(gameYear > 10)
                                {
                                    gameYear = 1000001000;
                                }
                            }
                            
                        }
                    }
                    EventHandel.CallHSInforamtion(gameDay, gameSeason);
                }
                EventHandel.CallHDMYSInformation(gameHour, gameDay, gameMounth, gameYear, gameSeason);
            }
            EventHandel.CallHMInformation(gameMinute, gameHour);
            EventHandel.CallMHDSInformation(gameMinute, gameHour, gameDay, gameSeason);
            EventHandel.CallGetLightChangeTime(gameSeason, GetLightSwitch(), timeDuration);
        }
        //Debug.Log("Second" + gameSecond + "Minute" + gameMinute);
    }
    /// <summary>
    /// 返回当前的灯光状态同时获得到达该状态后经过的时间
    /// </summary>
    /// <returns></returns>
    public LightSwitch GetLightSwitch()
    {
        if (TimeSpan >= Setting.moring && TimeSpan < Setting.night)
        {
            timeDuration = (float)(TimeSpan - Setting.moring).TotalMinutes;
            return LightSwitch.moring;
        }
        if(TimeSpan < Setting.moring || TimeSpan >= Setting.night)
        {
            timeDuration = MathF.Abs((float)(TimeSpan - Setting.night).TotalMinutes);
            //Debug.Log(timeDuration);
            return LightSwitch.night;
        }
        else
            return LightSwitch.moring;
    }

    public SaveData GenerateSaveData()
    {
        SaveData saveData = new SaveData();
        saveData.gameTimeDict.Add("gameSecond", gameSecond);
        saveData.gameTimeDict.Add("gameMinute",gameMinute);
        saveData.gameTimeDict.Add("gameHour", gameHour);
        saveData.gameTimeDict.Add("gameDay", gameDay);
        saveData.gameTimeDict.Add("gameMounth", gameMounth);
        saveData.gameTimeDict.Add("gameSeason", (int)gameSeason);
        saveData.gameTimeDict.Add("gameYear",gameYear);

        return saveData;
    }

    public void RestorData(SaveData saveData)
    {
        gameSecond = saveData.gameTimeDict["gameSecond"];
        gameMinute = saveData.gameTimeDict["gameMinute"];
        gameHour = saveData.gameTimeDict["gameHour"];
        gameDay = saveData.gameTimeDict["gameDay"];
        gameMounth = saveData.gameTimeDict["gameMounth"];
        gameSeason = (Season)saveData.gameTimeDict["gameSeason"];
        gameYear = saveData.gameTimeDict["gameYear"];
    }
}
