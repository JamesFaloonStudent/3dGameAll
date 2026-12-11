using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Npc2TiredAction", story: "[Self] waits [WaitTime] Seconds then goes back to patrol", category: "Action", id: "c6d01143d71d8a7f277e7bab2aae639a")]
public partial class Npc2TiredAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<int> WaitTime;
    [SerializeReference] public BlackboardVariable<NPC2States> State;

    private float startTime;

    private NPC2FSMController _fsmController;

    protected override Status OnStart()
    {
        var behaviorGraphAgent = GameObject.GetComponent<BehaviorGraphAgent>();

        behaviorGraphAgent.BlackboardReference.GetVariable("Self", out Self);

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

        _fsmController.Stop();
        startTime = Time.time;
        return Status.Running;
    }


    protected override Status OnUpdate()
    {
        if (Time.time - startTime < WaitTime.Value) return Status.Running;

        if (_fsmController.ShouldCheer())
        {
            State.Value = NPC2States.Cheer;
            return Status.Success;
        }

        State.Value = NPC2States.Patrol;
        return Status.Success;
    }
}
