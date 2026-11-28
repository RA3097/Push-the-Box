using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class GameObjectEnable : GameAction
{
    public bool bEnable = true;
    public List<GameObject> gameObjects;
    public GameObjectEnable()
    {
        actionName = "Enables Game Object";
    }
    public override void Action() //this performs the action
    {
        foreach (GameObject go in gameObjects)
            go.SetActive(bEnable);
    }
}
