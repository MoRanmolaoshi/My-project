using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Light/LightDataSO")]
public class LightData_SO:ScriptableObject
{
    public List<LightData> lightDataSO;

    public LightData GetLightData(Season season,LightSwitch lightSwitch)
    {
        return lightDataSO.Find(l => l.season == season &&  l.lightSwitch == lightSwitch);
    }
}
[System.Serializable]
public class LightData 
{
    public LightSwitch lightSwitch;
    public Season season;
    public Color color;
    public float Strength;
}