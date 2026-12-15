using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "WaitAndIncrement", story: "See Player Wait And Increment Counter", category: "Action", id: "c7c44cb6e3ffb6ed552f02fd17547cd6")]
public partial class WaitAndIncrementAction : Action
{

    [SerializeReference] public BlackboardVariable<GameObject> Self;

    BehaviorGraphAgent _behaviorGraphAgent;

    private NPC3FSMController _fsmController;

    // how long the player has to stay out of sight before it counts
    private const float IncrementDelay = 2.0f;
    private float _timeOutOfSight;

    protected override Status OnStart()
    {
        _behaviorGraphAgent = GameObject.GetComponent<BehaviorGraphAgent>();
        _behaviorGraphAgent.BlackboardReference.GetVariable("Self", out Self);

        _fsmController = Self.Value.GetComponent<NPC3FSMController>();
        _fsmController.Stop();
        _timeOutOfSight = 0f;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (_fsmController.CanSeePlayer())
        {
            _timeOutOfSight = 0f;
            return Status.Running;
        }

        _timeOutOfSight += Time.deltaTime;
        if (_timeOutOfSight < IncrementDelay) return Status.Running;

        // counted here, not in OnEnd, which also runs if the node is interrupted
        int timesSeen = PlayerPrefs.GetInt("PlayerSeen", 0) + 1;
        PlayerPrefs.SetInt("PlayerSeen", timesSeen);
        GameObject.FindGameObjectWithTag("ScoreHUD").GetComponent<PlayerPrefsHUDController>().UpdatePlayerSeenCounterText();

        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

