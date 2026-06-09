using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Sound : MonoBehaviour
{
    [SerializeField]private AudioSource effectAudioSource;
    public void InitEffectAudio(AudioDetails currentAudioDetails)
    {
        effectAudioSource.clip = currentAudioDetails.audioClip;
        effectAudioSource.volume = currentAudioDetails.soundVolume;
        effectAudioSource.pitch = Random.Range(currentAudioDetails.soundPitchMin, currentAudioDetails.soundPitchMax);
    }
}
