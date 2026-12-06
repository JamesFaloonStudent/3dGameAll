using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Patrol 3 Different Spots", story: "pick three different spots a patrol them", category: "Action", id: "98954748deb1a7a35330db7d065df185")]
public partial class Patrol3DifferentSpotsAction : Action
{

    [SerializeReference] public BlackboardVariable<NavMeshStates> state;


    BehaviorGraphAgent behaviourGraphAgent;


    private FSMNavMeshMoving mover;



    protected override Status OnStart()
    {

        behaviourGraphAgent = GameObject.GetComponent<BehaviorGraphAgent>();

        
        if (behaviourGraphAgent == null ||
            !behaviourGraphAgent.BlackboardReference.GetVariable("State", out state))
        {
            Debug.LogError("Blackboard variable 'State' not found on " + GameObject.name);
            return Status.Failure;
        }

        // GameObject = the bot that owns this Behavior graph
        if (mover == null)
            mover = GameObject.GetComponent<FSMNavMeshMoving>();

        if (mover == null)
        {
            Debug.LogError("No FSMNavMeshMoving script on " + GameObject.name);
            return Status.Failure;
        }

        Debug.Log("Entering PATROL");
        mover.StartPatrol();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        // Still walking the route: stay in this node
        if (!mover.UpdatePatrol())
            return Status.Running;

        // Reached the last waypoint: switch the FSM to Wait
        state.Value = NavMeshStates.Wait;
        return Status.Success;
    }

    protected override void OnEnd()
    {
        Debug.Log("Exiting PATROL");
    }


 
}

