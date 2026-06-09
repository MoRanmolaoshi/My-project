using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class AudioManager : Singleton<AudioManager>
{
    public AudioSource BackgroundSource;
    public AudioSource AmbientSource;
    public SceneAudioDataSO SceneAudioDataSO;
    public AudioDataSO AudioDataSO;
    private float waitTime => Random.Range(1f, 3f);
    private Coroutine soundCorotinue;
    [Header("Mixer")]
    public AudioMixer audioMixer;
    public AudioMixerSnapshot normalShot;
    public AudioMixerSnapshot ambientShot;
    public AudioMixerSnapshot quiteShot;
    [Header("��ʱ����")]
    private AudioDetails currentBackGroudAudio;
    private AudioDetails currentAmbientAudio;
    private Weathers currentWeather;
    private void OnEnable()
    {
        EventHandel.AfterSceneLoad += AfterSceneLoad;
        EventHandel.GetAudioDetailsBbySoundName += GetAudioDetailsBbySoundName;
        EventHandel.GameSatrt += GameStart;
        EventHandel.EndGame += EndGame;
        EventHandel.ChangeAudioByWeather += ChangeAudioByWeather;
    }

    private void OnDisable()
    {
        EventHandel.AfterSceneLoad -= AfterSceneLoad;
        EventHandel.GetAudioDetailsBbySoundName -= GetAudioDetailsBbySoundName;
        EventHandel.GameSatrt -= GameStart;
        EventHandel.EndGame -= EndGame;
        EventHandel.ChangeAudioByWeather -= ChangeAudioByWeather;
    }

    private void AfterSceneLoad()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        SceneAudioClip sceneClip = SceneAudioDataSO.GetSceneAudioClip(sceneName,currentWeather);
        if(sceneClip != null )
        {
            AudioDetails backGroundClip = AudioDataSO.GetAudioDetails(sceneClip.backgroundClip,Weathers.sun);
            AudioDetails AmbientClip = AudioDataSO.GetAudioDetails(sceneClip.ambientClip,currentWeather);
            currentBackGroudAudio = backGroundClip;
            currentAmbientAudio = AmbientClip;
            if (soundCorotinue != null)
                StopCoroutine(soundCorotinue);
            if (backGroundClip != null && AmbientClip != null)
            {
                soundCorotinue = StartCoroutine(PlaySoundClip(backGroundClip, AmbientClip));
            }
            else if (backGroundClip != null)
            {
                PlayBackgroundClip(backGroundClip, 5f);
            }
            else if (AmbientClip != null)
            {
                PlayAmbientClip(AmbientClip, 1.5f);
            }
        }
        
    }
    private void GetAudioDetailsBbySoundName(SoundName soundName)
    {
        if(AudioDataSO.GetAudioDetails(soundName,currentWeather) != null)
        {
            EventHandel.CallStartEffectAudio(AudioDataSO.GetAudioDetails(soundName,currentWeather));
        }
    }

    private IEnumerator PlaySoundClip(AudioDetails backgroundAudio, AudioDetails AmbientAudio)
    {
        PlayAmbientClip(AmbientAudio,1.5f);
        yield return new WaitForSeconds(waitTime);
        PlayBackgroundClip(backgroundAudio,5f);
    }

    /// <summary>
    /// ���ű�������
    /// </summary>
    /// <param name="backgroundAudio">������������</param>
    private void PlayBackgroundClip(AudioDetails backgroundAudio,float transitionTime)
    { 
        if(BackgroundSource.isActiveAndEnabled)
        {
            audioMixer.SetFloat("Music Valum", GetValumDB(backgroundAudio.soundVolume));
            BackgroundSource.clip = backgroundAudio.audioClip;
            BackgroundSource.pitch = Random.Range(backgroundAudio.soundPitchMin, backgroundAudio.soundPitchMax);
            normalShot.TransitionTo(transitionTime);
            BackgroundSource.Play();
        }
    }
    /// <summary>
    /// ���Ż�����Ч
    /// </summary>
    /// <param name="AmbientAudio">������Ч����</param>
    private void PlayAmbientClip(AudioDetails AmbientAudio,float transitionTime)
    {
        if (AmbientSource.isActiveAndEnabled)
        {
            audioMixer.SetFloat("Ambient Valum", GetValumDB(AmbientAudio.soundVolume));
            AmbientSource.clip = AmbientAudio.audioClip;
            AmbientSource.pitch = Random.Range(AmbientAudio.soundPitchMin, AmbientAudio.soundPitchMax);
            ambientShot.TransitionTo(transitionTime);
            AmbientSource.Play();
        }
    }
    // public void ChangeMusicAudio(float value)
    // {
    //     audioMixer.SetFloat("Music Valum", value * 100 - 80);
    // }
    private float GetValumDB(float valum)
    {
        return (valum * 100 - 80);
    }

    private void GameStart(bool gameStart)
    {
        if(gameStart)
        {
            BackgroundSource.enabled = true;
            AmbientSource.enabled = true;
            if(currentAmbientAudio != null && currentBackGroudAudio != null)
            {
                soundCorotinue = StartCoroutine(PlaySoundClip(currentBackGroudAudio, currentAmbientAudio));
            }
        }
        else
        {
            BackgroundSource.enabled = false;
            AmbientSource.enabled = false;
        }
    }
    
    private void EndGame()
    {
        if (soundCorotinue != null)
            StopCoroutine(soundCorotinue);
        quiteShot.TransitionTo(1f);
    }
    
    private void ChangeAudioByWeather(Weathers weathers)
    {
       currentWeather = weathers;
       AfterSceneLoad();
    }

}