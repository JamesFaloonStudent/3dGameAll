using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "NPC3Patrol", story: "[Self] Patrols [Waypoints] [Number] Of Times", category: "Action", id: "1b06d6ff8cd2a20e4f27c08ad8696f2d")]
public partial class Npc3PatrolAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<List<GameObject>> Waypoints;
    [SerializeReference] public BlackboardVariable<int> Number;


    private int currentWaypoint = 0;


    private NPC3FSMController _fsmController;



    protected override Status OnStart()
    {
        var behaviorGraphAgent = GameObject.GetComponent<BehaviorGraphAgent>();

        _fsmController = Self.Value.GetComponent<NPC3FSMController>();
        if (_fsmController == null)
        {
            Debug.LogError("Failed to get NPC3FSMController component from Self");
            return Status.Failure;
        }

        behaviorGraphAgent.BlackboardReference.GetVariable("Self", out Self);

        behaviorGraphAgent.BlackboardReference.GetVariable("Waypoints", out Waypoints);

        if (Waypoints.Value == null || Waypoints.Value.Count == 0)
        {
            Debug.LogError("Waypoints list is null or empty");
            return Status.Failure;
        }


        behaviorGraphAgent.BlackboardReference.GetVariable("Number", out Number);

        return GoToCurrentWaypoint() ? Status.Running : Status.Failure;
    }



     private bool GoToCurrentWaypoint()
    {
        GameObject waypoint = Waypoints.Value[currentWaypoint];

        // The blackboard asset can only hold the waypoint prefabs, whose positions are not
        // where they were placed in the level, so use the scene object with the same name.
        if (waypoint != null && !waypoint.scene.IsValid())
        {
            waypoint = GameObject.Find(waypoint.name);
        }

        if (waypoint == null)
        {
            Debug.LogError($"Waypoint {currentWaypoint} is missing from the scene");
            return false;
        }

        if (!_fsmController.GoTo(waypoint.transform.position))
        {
            Debug.LogError($"{waypoint.name} is not near the NavMesh");
            return false;
        }

        return true;
    }



    protected override Status OnUpdate()
    {

        if (_fsmController.CanSeePlayer())
        {
            return Status.Success;
        }

        if (!_fsmController.HasArrived()) return Status.Running;

        currentWaypoint = (currentWaypoint + 1) % Waypoints.Value.Count;

        return GoToCurrentWaypoint() ? Status.Running : Status.Failure;
    }

    protected override void OnEnd()
    {
    }
}

