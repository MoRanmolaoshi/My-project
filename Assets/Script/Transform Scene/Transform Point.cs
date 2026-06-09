using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
namespace Mor.Tranform
{
    public class TransformPoint : MonoBehaviour
    {
        [SceneName]
        public string SceneToGo;
        public Vector3 PositionToGO;
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if(collision.CompareTag("Player"))
            {
                EventHandel.CallSceneChange(SceneToGo, PositionToGO);
            }
        }
    }
}

