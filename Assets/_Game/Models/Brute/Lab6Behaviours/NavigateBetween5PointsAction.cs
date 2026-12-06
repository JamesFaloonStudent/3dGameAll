using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "NavigateBetween5Points", story: "user goes though 5 points then switches to dancing", category: "Action", id: "408c2780f0df078596895db83ea802e5")]
public partial class NavigateBetween5PointsAction : Action
{

    private Lab6NavMeshMoving mover;
    private BlackboardVariable<bool> crossed;

    protected override Status OnStart()
    {
        BehaviorGraphAgent graphAgent = GameObject.GetComponent<BehaviorGraphAgent>();
        if (graphAgent == null ||
            !graphAgent.BlackboardReference.GetVariable("Crossed5Waypoints", out crossed))
        {
            Debug.LogError("Blackboard variable 'Crossed5Waypoints' not found on " + GameObject.name);
            return Status.Failure;
        }

        mover = GameObject.GetComponent<Lab6NavMeshMoving>();
        if (mover == null)
        {
            Debug.LogError("No Lab6NavMeshMoving script on " + GameObject.name);
            return Status.Failure;
        }

        mover.StartMoving();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (!mover.UpdateMoving())
            return Status.Running;

        // Route finished: stop and let the graph move on to the dance
        mover.StopMoving();
        crossed.Value = true;
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}
