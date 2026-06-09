using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName =("sceneChangePath/SceneChangeData"))]
public class SceneChangeData_SO :ScriptableObject 
{
    public List<SceneChangePath> sceneChangePaths = new List<SceneChangePath>();
}
