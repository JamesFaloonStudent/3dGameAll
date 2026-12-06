using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Set Brute Trigger Action", story: "Set [TriggerName] on [Self]", category: "Action", id: "94a62ffae8959178f72e159dc94893b6")]
public partial class SetBruteTriggerAction : Action
{
    [SerializeReference] public BlackboardVariable<string> TriggerName;
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    private const string DanceStateName = "Dancing";
    private const float EnterTimeout = 2.0f;

    private Animator animator;
    private bool enteredDance;
    private float startTime;

    protected override Status OnStart()
    {
        animator = Self.Value.GetComponentInChildren<Animator>();
        if (animator == null)
        {
            Debug.LogWarning("No Animator found on " + Self.Value.name);
            return Status.Failure;
        }

        // Fall back to StartDancing if the node field is not linked to the blackboard
        string trigger = string.IsNullOrEmpty(TriggerName?.Value) ? "StartDancing" : TriggerName.Value;

        enteredDance = false;
        startTime = Time.time;
        animator.SetTrigger(trigger);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        bool dancing = animator.GetCurrentAnimatorStateInfo(0).IsName(DanceStateName);

        if (dancing)
        {
            enteredDance = true;
            return Status.Running;
        }
        if (!enteredDance)
        {
            if (Time.time - startTime < EnterTimeout) return Status.Running;
            Debug.LogWarning("Animator never entered the " + DanceStateName + " state");
        }

        // Dance is over: reset so the Brute travels the waypoints again
        BehaviorGraphAgent graphAgent = GameObject.GetComponent<BehaviorGraphAgent>();
        if (graphAgent == null ||
            !graphAgent.SetVariableValue("Crossed5Waypoints", false))
        {
            Debug.LogError("Could not reset 'Crossed5Waypoints' on " + GameObject.name);
            return Status.Failure;
        }

        return Status.Success;
    }
}
