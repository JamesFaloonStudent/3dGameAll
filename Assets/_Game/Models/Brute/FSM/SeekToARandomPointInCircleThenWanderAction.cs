using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Seek to a random point in circle then wander", story: "seek to a random point in circle then wander", category: "Action", id: "9029874abb0a7b0f469850cf5e949436")]
public partial class SeekToARandomPointInCircleThenWanderAction : Action
{

    public BlackboardVariable<FSMBehaviourStates> state;

    BehaviorGraphAgent behaviourGraphAgent;

    private FSMSeek seekBehaviour;


    protected override Status OnStart()
    {
        behaviourGraphAgent = GameObject.GetComponent<BehaviorGraphAgent>();
        behaviourGraphAgent.BlackboardReference.GetVariable("FSMBehaviourStates", out state);
        seekBehaviour = GameObject.GetComponent<FSMSeek>();
        // Only one steering behaviour may drive the agent at a time
        GameObject.GetComponent<FSMWander>().StopWandering();
        seekBehaviour.StartSeeking();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (seekBehaviour.UpdateSeeking())
        {
            Debug.Log("Finished SEEKING");
            seekBehaviour.StopSeeking();

            Debug.Log("Switching FSM to Wander");
            state.Value = FSMBehaviourStates.Wander;

            return Status.Success;
        }
        
        return Status.Running;
    }

    protected override void OnEnd()
    {
        seekBehaviour.StopSeeking();
    }
}

