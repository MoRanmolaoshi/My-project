using Mor.Save;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
public class TimeLineManager : Singleton<TimeLineManager>,ISavable
{
    public PlayableDirector startDirector;
    private PlayableDirector currentDirector;
    private bool isPause;
    private InputSystem inputSystem;
    public bool isDone;

    public string Guid => GetComponent<DataGuid>().guid;

    protected override void Awake()
    {
        base.Awake();
        currentDirector = startDirector;
        inputSystem = new InputSystem();
    }
    private void OnEnable()
    {
        inputSystem.Enable();
        inputSystem.Player.Talk.started += NextDailogue;
        EventHandel.AfterSceneLoad += AfterSceneLoad;
    }
    private void OnDisable()
    {
        inputSystem.Player.Talk.started -= NextDailogue;
        inputSystem.Disable();
        EventHandel.AfterSceneLoad -= AfterSceneLoad;
    }
    private void Start()
    {
        ISavable savable = this;
        savable.RegistSavable();
    }
    private void NextDailogue(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        if(isPause&&isDone)
        {
            currentDirector.playableGraph.GetRootPlayable(0).SetSpeed(1d);
            isPause = false;
        }
    }
    private void AfterSceneLoad()
    {
        var director = FindObjectOfType<PlayableDirector>();
        if (director != null)
        {
            currentDirector = director;
            StartCoroutine(PlayTimeLine(currentDirector));
        }
        else
        {
            return;
        }
    }
    private IEnumerator PlayTimeLine(PlayableDirector director)
    {
        director.Play();
        yield return new WaitWhile(() => director.state == PlayState.Playing);
        director.gameObject.SetActive(false);
    }
    public void PauseTimeLine(PlayableDirector director)
    {
        isPause = true;
        currentDirector = director;
        currentDirector.playableGraph.GetRootPlayable(0).SetSpeed(0d);
    }

    public SaveData GenerateSaveData()
    {
        SaveData saveData = new SaveData();
        saveData.TimeLineIsDone = isDone;
        return saveData;
    }

    public void RestorData(SaveData saveData)
    {
        isDone = saveData.TimeLineIsDone;
    }
}
