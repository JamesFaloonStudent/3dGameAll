using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wander as long as you are not past a certain distance", story: "Wander as long as your not past a certain distance", category: "Action", id: "5671a86eac7ceb787f9c48891498e525")]
public partial class WanderAsLongAsYouAreNotPastACertainDistanceAction : Action
{


    public BlackboardVariable<FSMBehaviourStates> state;

    BehaviorGraphAgent behaviourGraphAgent;

    private FSMWander wanderBehaviour;




    protected override Status OnStart()
    {
        behaviourGraphAgent = GameObject.GetComponent<BehaviorGraphAgent>();
        behaviourGraphAgent.BlackboardReference.GetVariable("FSMBehaviourStates", out state);
        wanderBehaviour = GameObject.GetComponent<FSMWander>();

        if (wanderBehaviour == null)
        {
            Debug.LogError("No FSMWander script on " + GameObject.name);
            return Status.Failure;
        }



        Debug.Log("Starting to WANDER");
        // Only one steering behaviour may drive the agent at a time
        GameObject.GetComponent<FSMSeek>().StopSeeking();
        wanderBehaviour.StartWandering();

        return Status.Running;
    }

    protected override Status OnUpdate()
    {

         // Still walking the route: stay in this node
        if (wanderBehaviour.UpdateWandering())
            return Status.Running;
        Debug.Log("Finished WANDERING");
        wanderBehaviour.StopWandering();


        Debug.Log("Switching FSM to Seek");
        state.Value = FSMBehaviourStates.Seek;


        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

