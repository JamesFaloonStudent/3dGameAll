using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "NPC2CheerAction", story: "while [Self] sees [Player] Set [Dance] Trigger", category: "Action", id: "0be75d534880739e4124c8432816bac9")]
public partial class Npc2CheerAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<string> Dance;

    BehaviorGraphAgent _behaviorGraphAgent;

    private NPC2FSMController _fsmController;

    private BlackboardVariable<NPC2States> _state;
    private float startTime;
    private bool danceStarted;


    protected override Status OnStart()
    {
        _behaviorGraphAgent = GameObject.GetComponent<BehaviorGraphAgent>();
        _behaviorGraphAgent.BlackboardReference.GetVariable("Self", out Self);
        _behaviorGraphAgent.BlackboardReference.GetVariable("Player", out Player);
        _behaviorGraphAgent.BlackboardReference.GetVariable("Dance", out Dance);

        if (!_behaviorGraphAgent.BlackboardReference.GetVariable("NPC2States", out _state))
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
        _fsmController.SetDanceTrigger();
        startTime = Time.time;
        danceStarted = false;
        return Status.Running;
    }

    // stays running until the dance animation has finished
    protected override Status OnUpdate()
    {
        if (_fsmController.IsDancing())
        {
            danceStarted = true;
            return Status.Running;
        }

        // the animator needs a moment to react to the trigger
        if (!danceStarted && Time.time - startTime < 0.5f) return Status.Running;

        _fsmController.StartDanceCooldown();
        _state.Value = NPC2States.Patrol;
        return Status.Success;
    }

    protected override void OnEnd()
    {
        if (_fsmController != null) _fsmController.ResetDanceTrigger();
    }
}
