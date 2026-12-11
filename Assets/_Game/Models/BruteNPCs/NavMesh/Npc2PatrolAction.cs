using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "NPC2PatrolAction", story: "[Self] Patrols [Waypoints] Till [Number] Explored", category: "Action", id: "f2e56d850131b6ca7d8b1fdb64cb0606")]
public partial class Npc2PatrolAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<List<GameObject>> Waypoints;
    [SerializeReference] public BlackboardVariable<int> Number;
    [SerializeReference] public BlackboardVariable<NPC2States> State;

    // kept between patrols so the NPC carries on from where it stopped
    private int currentWaypoint = 0;
    private int explored = 0;

    private NPC2FSMController _fsmController;


    protected override Status OnStart()
    {
        // State is not linked in the graph, so look up the variable the Switch node reads
        var behaviorGraphAgent = GameObject.GetComponent<BehaviorGraphAgent>();

        if (!behaviorGraphAgent.BlackboardReference.GetVariable("NPC2States", out State))
        {
            Debug.LogError("NPC2States blackboard variable not found");
            return Status.Failure;
        }

        _fsmController = Self.Value.GetComponent<NPC2FSMController>();
        if (_fsmController == null)
        {
            Debug.LogError("Failed to get NPC2FSMController component from Self");
            return Status.Failure;
        }

        if (Waypoints.Value == null || Waypoints.Value.Count == 0)
        {
            Debug.LogError("Waypoints list is null or empty");
            return Status.Failure;
        }

        explored = 0;
        return GoToCurrentWaypoint() ? Status.Running : Status.Failure;
    }


    protected override Status OnUpdate()
    {
        

        if (_fsmController.ShouldCheer())
        {
            State.Value = NPC2States.Cheer;
            return Status.Success;
        }
        if (!_fsmController.HasArrived()) return Status.Running;

        currentWaypoint = (currentWaypoint + 1) % Waypoints.Value.Count;
        explored++;

        if (explored >= Number.Value)
        {
            State.Value = NPC2States.Tired;
            return Status.Success;
        }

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
}
