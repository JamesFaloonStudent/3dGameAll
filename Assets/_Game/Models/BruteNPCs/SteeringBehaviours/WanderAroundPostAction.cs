using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "WanderAroundPost", story: "[Self] [Wanders] Around [Post]", category: "Action", id: "c01d4c41bc40219f17232744f0562b36")]
public partial class WanderAroundPostAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<States> State;
    [SerializeReference] public BlackboardVariable<GameObject> Post;

    BehaviorGraphAgent behaviorGraphAgent;


    Npc1Wander wander;


    private Vector3 _origin;

    // set from the MaxWanderDistance blackboard variable, 20 if there isn't one
    private float maxWanderDistance = 20f;


   

    protected override Status OnStart()
    {

        behaviorGraphAgent = GameObject.GetComponent<BehaviorGraphAgent>();
        behaviorGraphAgent.BlackboardReference.GetVariable("Self", out Self);
        behaviorGraphAgent.BlackboardReference.GetVariable("Post", out Post);
        behaviorGraphAgent.BlackboardReference.GetVariable("State", out State);
        
        wander = Self.Value.GetComponent<Npc1Wander>();
        if (wander == null) return Status.Failure;
        wander.enabled = true;

        Npc1Seek seek = Npc1Seek.FindOn(Self.Value);
        if (seek != null) seek.enabled = false;

        if (behaviorGraphAgent.BlackboardReference.GetVariable("MaxWanderDistance", out BlackboardVariable<float> distance))
            maxWanderDistance = distance.Value;

        _origin = Post.Value.transform.position;

        return Status.Running;
    }



    // calculate if Self is within a certain distance of Post, if not, move towards Post, if yes, wander around Post
    private bool IsWithinWanderDistance()
    {
        Vector3 offset = Self.Value.transform.position - _origin;
        offset.y = 0;                                    // ignore height
        return offset.sqrMagnitude <= maxWanderDistance * maxWanderDistance;
    }



    

    protected override Status OnUpdate()
    {
        if (IsWithinWanderDistance())
            return Status.Running;          

        State.Value = States.Seek;          
        return Status.Success;
    }

    protected override void OnEnd()
    {
        if (wander != null) wander.enabled = false;
    }
}
