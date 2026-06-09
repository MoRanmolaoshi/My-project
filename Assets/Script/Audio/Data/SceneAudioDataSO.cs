using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "AudioData/SceneAudioData")]
public class SceneAudioDataSO : ScriptableObject
{
    public List<SceneAudioClip> sceneAudioClips = new List<SceneAudioClip>();

    public SceneAudioClip GetSceneAudioClip(string sceneName,Weathers wether)
    {
        return sceneAudioClips.Find(c => c.sceneName == sceneName && c.wether == wether);
    }
}
[System.Serializable]
public class SceneAudioClip
{
    [SceneName] public string sceneName;
    public SoundName ambientClip;
    public SoundName backgroundClip;
    public Weathers wether;
}

