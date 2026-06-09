using Mor.Save;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Mor.Tranform 
{
    public class TransformManager : Singleton<TransformManager>, ISavable
    {
        
        [SceneName]
        public string startSceneName = string.Empty;
        private CanvasGroup fadeCanvasGroup;
        private bool isFade;
        public Dictionary<string,int> sceneArriveFrequency = new Dictionary<string, int>();
        public string Guid => GetComponent<DataGuid>().guid;

        private void Start()
        {
            ISavable savable = this;
            savable.RegistSavable();
            fadeCanvasGroup = FindObjectOfType<CanvasGroup>();
        }
        private void OnEnable()
        {
            EventHandel.SceneChange += EventHandel_SceneChange;
            EventHandel.StartNewGame += StartNewGame;
            EventHandel.EndGame += EndGame;
        }
        private void OnDisable()
        {
            EventHandel.SceneChange -= EventHandel_SceneChange;
            EventHandel.StartNewGame -= StartNewGame;
            EventHandel.EndGame -= EndGame;
        }
        private void EventHandel_SceneChange(string SceneToGo, Vector3 PositionToGo)
        {
            if(sceneArriveFrequency.ContainsKey(SceneToGo))
            {
                sceneArriveFrequency[SceneToGo] += 1; 
            }
            else
            {
                sceneArriveFrequency.Add(SceneToGo,1);
            }
            if(!isFade)
            {
                StartCoroutine(LoadNewScene(SceneToGo, PositionToGo));
            }
        }
        private void StartNewGame(int obj)
        {
            StartCoroutine(LoadSceneSetActive(startSceneName));
        }
        private void EndGame()
        {
            StartCoroutine(UnLoadScene());
        }

        /// <summary>
        /// 切换场景
        /// </summary>
        /// <param name="sceneName">要去的场景名</param>
        /// <param name="TargetPositon">要到达的位置</param>
        /// <returns></returns>
        public IEnumerator LoadNewScene(string sceneName, Vector3 TargetPositon)
        {
            EventHandel.CallBeforeSceneUnLoad();

            yield return Fade(1);

            yield return SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());

            yield return LoadSceneSetActive(sceneName);

            EventHandel.CallPositionChange(TargetPositon);

            EventHandel.CallAfterSceneLoad();

            yield return Fade(0);
        }
        /// <summary>
        /// 游戏开始时加载场景
        /// </summary>
        /// <param name="GameScene">场景名</param>
        /// <returns></returns>
        public IEnumerator LoadSceneSetActive(string GameScene)
        {
            yield return SceneManager.LoadSceneAsync(GameScene, LoadSceneMode.Additive);

            Scene newLoadScene = SceneManager.GetSceneAt(SceneManager.sceneCount - 1);

            SceneManager.SetActiveScene(newLoadScene);

            EventHandel.CallAfterSceneLoad();
        }
        /// <summary>
        /// 场景淡入淡出
        /// </summary>
        /// <param name="targetAlpha">目标透明的，1为黑，0为透明</param>
        /// <returns></returns>
        public IEnumerator Fade(float targetAlpha)
        {
            isFade = true;
            fadeCanvasGroup.blocksRaycasts = true;
            var speed = Mathf.Abs(targetAlpha - fadeCanvasGroup.alpha) / Setting.fadeDuration;
            while(!Mathf.Approximately(fadeCanvasGroup.alpha, targetAlpha))
            {
                fadeCanvasGroup.alpha = Mathf.MoveTowards(fadeCanvasGroup.alpha,targetAlpha,speed*Time.deltaTime);
                yield return null;
            }
            fadeCanvasGroup.blocksRaycasts = false;
            isFade = false; 
        }
        private IEnumerator LoadSaveDataScene(string sceneName)
        {
            yield return Fade(1);
            if (SceneManager.GetActiveScene().name != "SampleScene")
            {
                EventHandel.CallBeforeSceneUnLoad();
                //Debug.Log(SceneManager.GetActiveScene().name);
                yield return SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene().buildIndex);
            }
            // 以附加模式加载新场景
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

            // 将新加载的场景设为激活场景
            Scene newScene = SceneManager.GetSceneByName(sceneName);
            SceneManager.SetActiveScene(newScene);
            EventHandel.CallAfterSceneLoad();
            yield return Fade(0);
        }
        private IEnumerator UnLoadScene()
        {
            EventHandel.CallBeforeSceneUnLoad();
            yield return Fade(1);
            SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene().buildIndex);
            yield return Fade(0);
        }
        public SaveData GenerateSaveData()
        {
            SaveData saveData = new SaveData();
            saveData.gameCurrentScene = SceneManager.GetActiveScene().name;
            return saveData;
        }

        public void RestorData(SaveData saveData)
        {
            StartCoroutine(LoadSaveDataScene(saveData.gameCurrentScene));
        }
    }
}

