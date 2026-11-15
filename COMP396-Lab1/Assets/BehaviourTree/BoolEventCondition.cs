using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "BoolEvent", story: "[event] received", category: "Conditions", id: "2af10826ad60f5418aec222a7c97bfeb")]
public partial class BoolEventCondition : Condition
{
    [SerializeReference] public BlackboardVariable<BoolEventChannel> Event;
    private bool status = false;

    public override bool IsTrue()
    {
        return status;
    }

    public override void OnStart()
    {
        Event.Value.OnEventRaised += value => status = value;
    }

    public override void OnEnd()
    {
        Event.Value.OnEventRaised -= value => status = value;
    }
}
