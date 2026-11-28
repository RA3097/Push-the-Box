using System;
using UnityEngine;
[Serializable]
public class GameAction
{
    public string actionName;
    public float delay = 0f;
    public bool bState; //this is used for tracking whether or not the action is complete
    private Collider collider; //used for actions that require a reference to the triggering collider

    public void SetCollider(Collider col)
    {
        collider = col;
    }
    public virtual void Action() { }
    public virtual void ResetAction() { }
    public virtual void InitializeAction() { }
    public virtual void Setup() { } //used for editor setup
}

