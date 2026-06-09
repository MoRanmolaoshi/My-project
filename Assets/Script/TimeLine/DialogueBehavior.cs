using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Playables;
using Mor.dialogue;
[System.Serializable]
public class DialogueBehavior : PlayableBehaviour
{
    public DialogueData DialogueData;
    public PlayableDirector director;

    public override void OnPlayableCreate(Playable playable)
    {
        director = (playable.GetGraph().GetResolver() as PlayableDirector);
    }
    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        EventHandel.CallDialogueDataEvent(DialogueData);
        if (Application.isPlaying)
        {
            if (DialogueData.hasToPause)
            {
                //暂停准备播放下一条对话
                TimeLineManager.Instance.PauseTimeLine(director);
            }
        }
        else
        {
            if (!DialogueData.hasToPause)
            {
                EventHandel.CallDialogueDataEvent(null);
            }
        }
    }
    //在片段播放的每一帧运行
    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if (Application.isPlaying)
        {
            TimeLineManager.Instance.isDone = DialogueData.isDone;
        }
    }
    //当前片段播放完后执行
    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        EventHandel.CallDialogueDataEvent(null);
    }
    //当前轨道开始时执行
    public override void OnGraphStart(Playable playable)
    {
        EventHandel.CallChangeGameState(GameState.Pause);
        EventHandel.CallGameStart(false);
    }
    //当前轨道结束时执行
    public override void OnGraphStop(Playable playable)
    {
        EventHandel.CallChangeGameState(GameState.GamePlay);
        EventHandel.CallGameStart(true);
    }
}
