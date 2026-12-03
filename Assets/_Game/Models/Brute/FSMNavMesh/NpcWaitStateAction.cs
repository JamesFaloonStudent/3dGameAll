using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Npc Wait State", story: "Wait 5 Seconds Then Go To Patrol State", category: "Action", id: "196b539ef34448257aa08aef9ca7d72f")]
public partial class NpcWaitStateAction : Action
{

    BehaviorGraphAgent behaviourGraphAgent;

    [SerializeReference]
    public BlackboardVariable<float> waitTime;

    BlackboardVariable<NavMeshStates> state;


    float currentTime = 0f;

    private FSMNavMeshMoving mover;
   

    protected override Status OnStart()
    {

        if (mover == null)
            mover = GameObject.GetComponent<FSMNavMeshMoving>();

        if (mover == null)
        {
            Debug.LogError("No FSMNavMeshMoving script on " + GameObject.name);
            return Status.Failure;
        }


        Debug.Log("Entering WAIT");
        mover.StopMoving();

        behaviourGraphAgent = GameObject.GetComponent<BehaviorGraphAgent>();

        // making sure i get the blackboard variables from the behavior graph agent
        if (behaviourGraphAgent == null ||
            !behaviourGraphAgent.BlackboardReference.GetVariable("State", out state) ||
            !behaviourGraphAgent.BlackboardReference.GetVariable("WaitTime", out waitTime))
        {
            Debug.LogError("Blackboard variable 'State' or 'WaitTime' not found on " + GameObject.name);
            return Status.Failure;
        }

        currentTime = waitTime.Value;   // restart the timer every time we enter WAIT

        return Status.Running;
    }


    protected override Status OnUpdate()
    {
        currentTime -= Time.deltaTime;

        if (currentTime <= 0.0f)
        {
            state.Value = NavMeshStates.Patrol;
            return Status.Success;
        }

        return Status.Running;   // was Success, so the wait ended immediately
    }

    protected override void OnEnd()
    {
        Debug.Log("Exiting WAIT");
    }
}

