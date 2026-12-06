using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Crossed5Waypoints", story: "AI crossed 5 waypoints", category: "Conditions", id: "9c7daf29c3fb14c498411df53fd4d1f3")]
public partial class Crossed5WaypointsCondition : Condition
{

    private BlackboardVariable<bool> crossed;

    // This guards the navigation branch, so it passes while the route is NOT yet crossed.
    // When it fails, "Try In Order" falls through to the dance branch.
    public override bool IsTrue()
    {
        return crossed == null || !crossed.Value;
    }

    public override void OnStart()
    {
        BehaviorGraphAgent graphAgent = GameObject.GetComponent<BehaviorGraphAgent>();
        if (graphAgent == null ||
            !graphAgent.BlackboardReference.GetVariable("Crossed5Waypoints", out crossed))
        {
            Debug.LogError("Blackboard variable 'Crossed5Waypoints' not found on " + GameObject.name);
        }
    }

    public override void OnEnd()
    {
    }
}
