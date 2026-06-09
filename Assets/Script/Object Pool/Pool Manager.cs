using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Pool;
public class PoolManager : MonoBehaviour
{
    public List<GameObject> poolPrefabList;
    public List<ObjectPool<GameObject>> poolEffectList = new List<ObjectPool<GameObject>>();
    public Queue<GameObject> soundQue = new Queue<GameObject>();

    private void OnEnable()
    {
        EventHandel.ParticleEffectEvent += ParticleEffectEvent;
        EventHandel.StartEffectAudio += InitEffectAudio;
    }
    private void OnDisable()
    {
        EventHandel.ParticleEffectEvent -= ParticleEffectEvent;
        EventHandel.StartEffectAudio -= InitEffectAudio;
    }
    private void Start()
    {
        CreatePool();
    }
    /// <summary>
    /// 生成对象池
    /// </summary>
    private void CreatePool()
    {
        foreach (GameObject poolPrefab in poolPrefabList)
        {
            Transform parent = new GameObject(poolPrefab.name).transform;
            parent.SetParent(transform);
            var pool = new ObjectPool<GameObject>(
                () => Instantiate(poolPrefab, parent),
                e => { e.SetActive(true); },
                e => { e.SetActive(false); },
                e => { Destroy(e); }
                );
            poolEffectList.Add(pool);
        }
    }
    private void ParticleEffectEvent(ParticaleEffect particaleEffect, Vector3 effectPos)
    {
        ObjectPool<GameObject> objectPool = particaleEffect switch
        {
            //WORKFOLLOW:根据特效补全
            ParticaleEffect.LeaveFalling1 => poolEffectList[0],
            ParticaleEffect.LeaveFalling2 => poolEffectList[1],
            ParticaleEffect.Rock => poolEffectList[2],
            ParticaleEffect.ReapableScenery => poolEffectList[3],
            _ => null,
        };
        GameObject obj = objectPool.Get();
        obj.transform.position = effectPos;
        StartCoroutine(ReleaseRoutine(objectPool, obj));
    }
    private IEnumerator ReleaseRoutine(ObjectPool<GameObject> pool,GameObject obj)
    {
        yield return new WaitForSeconds(2f);
        pool.Release(obj);
    }
    private void CreatSoundPool()
    {
        Transform parent = new GameObject(poolPrefabList[4].name).transform;
        parent.SetParent(transform);
        for (int i = 0; i < 20; i++)
        {
            var newObj = Instantiate(poolPrefabList[4], parent);
            newObj.SetActive(false);
            soundQue.Enqueue(newObj);
        }
    }
    private GameObject GetSound()
    {
        if(soundQue.Count < 2)
        {
            CreatSoundPool();
        }
        return soundQue.Dequeue();
    }
    private void InitEffectAudio(AudioDetails audioDetails)
    {
        GameObject obj = GetSound();
        obj.GetComponent<Sound>().InitEffectAudio(audioDetails);
        obj.SetActive(true);
        StartCoroutine(DisableSound(obj, audioDetails.audioClip.length));
    }
    private IEnumerator DisableSound(GameObject obj,float duration)
    {
        yield return new WaitForSeconds(duration);
        obj.SetActive(false);
        soundQue.Enqueue(obj);
    }
}
