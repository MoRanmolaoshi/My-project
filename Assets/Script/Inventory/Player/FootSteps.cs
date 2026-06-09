using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FootSteps : MonoBehaviour
{
    public void StartRunFootEffect()
    {
        EventHandel.CallGetAudioDetailsBbySoundName(SoundName.FootStepHard);
    }
    public void StartMoveFootEffect()
    {
        EventHandel.CallGetAudioDetailsBbySoundName(SoundName.FootStepSoft);
    }
}
