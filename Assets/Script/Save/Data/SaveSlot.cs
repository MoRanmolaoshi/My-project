using Mor.Tranform;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Mor.Save 
{
    public class SaveSlot
    {
        /// <summary>
        /// string: 数据的GUID，saveData:对应GUID的数据
        /// </summary>
        public Dictionary<string,SaveData> SlotSaveData = new Dictionary<string,SaveData>();

        #region 存档界面UI信息
        public string UITimeText
        { get
            {
                var key = TimeManager.Instance.Guid;
                if (SlotSaveData.ContainsKey(key))
                {
                    var TimeData = SlotSaveData[key];
                    return TimeData.gameTimeDict["gameYear"] + "年/" + (Season)TimeData.gameTimeDict["gameSeason"] + "/" + TimeData.gameTimeDict["gameMounth"] + "月/" + TimeData.gameTimeDict["gameDay"] + "日";
                }
                else
                {
                    return string.Empty;
                }
            }
        }
        public string UISceneText
        {
            get
            {
                var key = TransformManager.Instance.Guid;
                if(SlotSaveData.ContainsKey(key))
                {
                    var sceneData = SlotSaveData[key];
                    //Debug.Log(sceneData.gameCurrentScene);
                    var sceneName = sceneData.gameCurrentScene switch
                    {
                        "Frist Scene" => "牧场",
                        "Home Scene" => "木屋",
                        "Square Scene" => "集市",
                        "Beach Scene" => "海滩",
                        _ => "??"
                    };
                    return sceneName;
                }
                return string.Empty;
            }
        }
        #endregion
    }
}

