using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

[RequireComponent(typeof(NavMeshAgent), typeof(Animator))]
public class NavMeshMoving : MonoBehaviour
{

    private NavMeshAgent agent;
    private Animator animator;


    private float angle = 0.0f;


   private List<Vector3> waypoints = new List<Vector3>()
   {
       
        new Vector3(22f, -1.5f, -15f),   // south-east
        new Vector3(22f, -1.5f,   6f),   // east, between Arch2 and cylinder
        new Vector3(9.16f, -1.5f,  25f),   // north of cylinder
        new Vector3(9.16f, -1.5f,  8f),   // south of cylinder
        new Vector3( -6f, -1.5f,  10f),   // north-west
        new Vector3( -6f, -1.5f,   -15f),   // west, between Arch2 and cylinder
   };

    [SerializeField]
    private float arriveThreshold = 0.5f;

    [SerializeField] private float sampleRadius = 2.0f;

    private int currentWaypoint = 0;



    [SerializeField]
    private float angularDampeingTime = 5.0f;
    [SerializeField]
    private float deadZone = 10.0f;

    private readonly int MoveXHashCode = Animator.StringToHash("MoveX");
    private readonly int MoveZHashCode = Animator.StringToHash("MoveZ");



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

         GoTo(currentWaypoint);



    }


    private void OnAnimatorMove()
    {
        if (Time.deltaTime <= 0f) return;

        agent.velocity = animator.deltaPosition / Time.deltaTime;
    }


    void CalculateMovement()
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


      bool GoTo(int index)
     {
         if (NavMesh.SamplePosition(waypoints[index], out NavMeshHit hit, sampleRadius, NavMesh.AllAreas))
         {
             agent.SetDestination(hit.position);
             return true;
         }
         return false;
     }


     
    bool HasArrived()
    {
        if (agent.pathPending) return false;  
        if (agent.remainingDistance > agent.stoppingDistance + arriveThreshold) return false;
        return !agent.hasPath || agent.velocity.sqrMagnitude < 0.01f;
    }






     void Patrol()
        {
            if (waypoints.Count == 0) return;
            if (!HasArrived()) { return; }
           

            // used to avoid getting stuck if the next waypoint is unreachable
            for (int tries = 0; tries < waypoints.Count; tries++)
            {
                currentWaypoint = (currentWaypoint + 1) % waypoints.Count;  
                if (GoTo(currentWaypoint)) break;
            }
        }


    // Update is called once per frame
    void Update()
    {
        Patrol();

        CalculateMovement();

    }




}
