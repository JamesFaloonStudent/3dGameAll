using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SeekPost", story: "[Self] seeks back to [Post]", category: "Action", id: "a49080b3f2474da19c7cdfad6ce170ed")]
public partial class SeekPostAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Post;
    [SerializeReference] public BlackboardVariable<States> State;

    // how close (ignoring height) Self gets to the post's centre before it stops seeking.
    // The post and the NPC touch at about 1 unit, so this stops just short of it.
    // A const so the value saved in the graph can't override it.
    const float ArriveDistance = 2f;

    // speed Self is given away from the post on arrival, so momentum doesn't carry it into the post
    const float LeaveSpeed = 2f;

    Npc1Seek seek;


    protected override Status OnStart()
    {
        BehaviorGraphAgent behaviorGraphAgent = GameObject.GetComponent<BehaviorGraphAgent>();
        behaviorGraphAgent.BlackboardReference.GetVariable("Self", out Self);
        behaviorGraphAgent.BlackboardReference.GetVariable("Post", out Post);
        behaviorGraphAgent.BlackboardReference.GetVariable("State", out State);

        seek = Npc1Seek.FindOn(Self.Value);
        if (seek == null)
        {
            Debug.LogError(Self.Value.name + " needs an Npc1Seek component to seek back to its post");
            return Status.Failure;
        }

        Npc1Wander wander = Self.Value.GetComponent<Npc1Wander>();
        if (wander != null) wander.enabled = false;

        seek.useMouseInput = false;
        SetSeekTarget();
        seek.enabled = true;

        return Status.Running;
    }


    protected override Status OnUpdate()
    {
        SetSeekTarget();

        Vector3 offset = seek.target - Self.Value.transform.position;
        if (offset.sqrMagnitude > ArriveDistance * ArriveDistance)
            return Status.Running;

        Npc1SteeringAgent agent = Self.Value.GetComponent<Npc1SteeringAgent>();
        if (agent != null) agent.velocity = -offset.normalized * LeaveSpeed;

        State.Value = States.Wander;
        return Status.Success;
    }


    protected override void OnEnd()
    {
        if (seek != null) seek.enabled = false;
    }


    // the target is kept at Self's height so the NPC only steers along the ground
    private void SetSeekTarget()
    {
        Vector3 postPosition = Post.Value.transform.position;
        postPosition.y = Self.Value.transform.position.y;
        seek.target = postPosition;
    }
}
