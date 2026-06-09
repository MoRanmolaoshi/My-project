using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "AudioData/AudioClip")]
public class AudioDataSO : ScriptableObject
{
    public List<AudioDetails> audioDetailsList;

    public AudioDetails GetAudioDetails(SoundName name,Weathers weather)
    {
        return audioDetailsList.Find(a => a.audioName == name && a.weather == weather);
    }
}
[System.Serializable]
public class AudioDetails
{
    public SoundName audioName;
    public Weathers weather;
    public AudioClip audioClip;
    public float soundVolume;
    [Range(0.1f, 1.5F)]
    public float soundPitchMin;
    [Range(0.1f,1.5f)]
    public float soundPitchMax;
}