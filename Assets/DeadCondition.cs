using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "dead", story: "dead", category: "Conditions", id: "3dab439e8d5febe9df11b6d1fd3a0994")]
public partial class DeadCondition : Condition
{
    public Entity Self;

    public override bool IsTrue()
    {
        if (Self.died == true)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public override void OnStart()
    {
        
    }

    public override void OnEnd()
    {
    }
}
