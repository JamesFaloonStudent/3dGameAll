using UnityEngine;
using UnityEngine.AI;


public class NPC3FSMController : MonoBehaviour
{

    private NavMeshAgent agent;
    private Animator animator;

    private float angle = 0.0f;

    [SerializeField]
    private float angularDampeingTime = 5.0f;


    [SerializeField]
    private float deadZone = 10.0f;


    [SerializeField]
    private float arriveThreshold = 0.5f;

    [SerializeField]
    private float sampleRadius = 2.0f;



    [Header("Player view")]
    [SerializeField]
    private float viewDistance = 10.0f;
    [SerializeField]
    private float viewAngle = 90.0f;


    private readonly int MoveXHashCode = Animator.StringToHash("MoveX");
    private readonly int MoveZHashCode = Animator.StringToHash("MoveZ");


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


    public void Stop()
    {
        agent.ResetPath();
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

        return true; // Player is visible
    }






    
}