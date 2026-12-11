using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent), typeof(Animator))]
public class NPC2FSMController : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;

    private float angle = 0.0f;

    [SerializeField]
    private float arriveThreshold = 0.5f;

    [SerializeField]
    private float sampleRadius = 2.0f;

    [SerializeField]
    private float angularDampeingTime = 5.0f;
    [SerializeField]
    private float deadZone = 10.0f;

    private readonly int MoveXHashCode = Animator.StringToHash("MoveX");
    private readonly int MoveZHashCode = Animator.StringToHash("MoveZ");
    private readonly int StartDancingHashCode = Animator.StringToHash("StartDancing");
    private readonly int DancingStateHashCode = Animator.StringToHash("Dancing");


    [Header("Player view")]
    [SerializeField]
    private float viewDistance = 10.0f;
    [SerializeField]
    private float viewAngle = 90.0f;
    [SerializeField]
    private float eyeHeight = 1.6f;
    [SerializeField]
    private float danceCooldown = 10.0f;

    private float nextDanceTime;


    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }


    void Update()
    {
        CalculateMovement();
    }


    // the animation's root motion drives the agent, so the feet match the ground speed
    private void OnAnimatorMove()
    {
        if (Time.deltaTime <= 0f) return;

        agent.velocity = animator.deltaPosition / Time.deltaTime;
    }


    private void CalculateMovement()
    {
        Vector3 desired = agent.desiredVelocity;

        if (desired != Vector3.zero)
        {
            // rotate toward the desired direction
            angle = Vector3.Angle(transform.forward, desired);

            if (Mathf.Abs(angle) <= deadZone)
            {
                transform.LookAt(transform.position + desired);
            }
            else
            {
                transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(desired), Time.deltaTime * angularDampeingTime);
            }
        }

        // desired velocity in the character's local space, scaled to 0..1
        Vector3 local = transform.InverseTransformDirection(desired) / agent.speed;

        animator.SetFloat(MoveXHashCode, local.x, 0.1f, Time.deltaTime);
        animator.SetFloat(MoveZHashCode, local.z, 0.1f, Time.deltaTime);
    }


    public bool HasArrived()
    {
        if (agent.pathPending) return false;
        return agent.remainingDistance <= agent.stoppingDistance + arriveThreshold;
    }


    public bool GoTo(Vector3 position)
    {
        if (!NavMesh.SamplePosition(position, out NavMeshHit hit, sampleRadius, NavMesh.AllAreas))
        {
            return false;
        }
        return agent.SetDestination(hit.position);
    }


    public void SetDanceTrigger()
    {
        animator.SetTrigger(StartDancingHashCode);
    }



    public void ResetDanceTrigger()
    {
        animator.ResetTrigger(StartDancingHashCode);
    }


    // still true while blending out of the dance
    public bool IsDancing()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).shortNameHash == DancingStateHashCode) return true;
        return animator.IsInTransition(0) && animator.GetNextAnimatorStateInfo(0).shortNameHash == DancingStateHashCode;
    }


    public void StartDanceCooldown()
    {
        nextDanceTime = Time.time + danceCooldown;
    }


    // the player is in view and it has been long enough since the last dance
    public bool ShouldCheer()
    {
        return Time.time >= nextDanceTime && CanSeePlayer();
    }


    public bool CanSeePlayer()
    {
        GameObject player = GameObject.FindWithTag("Player");

        // Check if the player exists
        if (player == null) return false;

        // Check distance
        Vector3 directionToPlayer = player.transform.position - transform.position;
        if (directionToPlayer.magnitude > viewDistance) return false;

        // Check angle
        float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);
        if (angleToPlayer > viewAngle / 2f) return false;

        // Check for obstacles between our eyes and the player's chest
        Vector3 eyePosition = transform.position + Vector3.up * eyeHeight;
        Vector3 chestPosition = player.transform.position + Vector3.up;
        if (Physics.Linecast(eyePosition, chestPosition, out RaycastHit hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            if (!hit.transform.IsChildOf(player.transform))
            {
                return false; // Something is blocking the view
            }
        }

        return true; // Player is visible
    }


    public void Stop()
    {
        agent.ResetPath();
    }
}
