using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using System.Linq;


[RequireComponent(typeof(NavMeshAgent), typeof(Animator))]
public class FSMNavMeshMoving : MonoBehaviour
{

    private NavMeshAgent agent;
    private Animator animator;


    private float angle = 0.0f;


    [SerializeField] private string waypointTag = "Waypoint";

    private List<Vector3> _waypoints = new List<Vector3>();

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


      void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        LoadWaypoints();
    }

   void LoadWaypoints()
    {
        _waypoints = GameObject.FindGameObjectsWithTag(waypointTag)
            .OrderBy(go => go.name)
            .Select(go => go.transform.position)
            .ToList();
    }



    /// <summary>
    ///  Functions for the FSM to call when entering and updating the PATROL state
    /// </summary>


     // PATROL state: Enter
    public void StartPatrol()
    {
        agent.isStopped = false;
        currentWaypoint = 0;
        GoTo(currentWaypoint);
    }

    // PATROL state: Update
    // Returns true once the LAST waypoint has been reached
    public bool UpdatePatrol()
    {
        if (_waypoints.Count == 0) return true;
        if (!HasArrived()) return false;

        // Move on to the next reachable waypoint (skips unreachable ones)
        while (true)
        {
            currentWaypoint++;

            if (currentWaypoint >= _waypoints.Count) return true;   // finished the route
            if (GoTo(currentWaypoint)) return false;               // heading to the next point
        }
    }

    // WAIT state: Enter
    public void StopMoving()
    {
        agent.isStopped = true;
        agent.ResetPath();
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
         if (NavMesh.SamplePosition(_waypoints[index], out NavMeshHit hit, sampleRadius, NavMesh.AllAreas))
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
            if (_waypoints.Count == 0) return;
            if (!HasArrived()) { return; }
           

            // used to avoid getting stuck if the next waypoint is unreachable
            for (int tries = 0; tries < _waypoints.Count; tries++)
            {
                currentWaypoint = (currentWaypoint + 1) % _waypoints.Count;  
                if (GoTo(currentWaypoint)) break;
            }
        }


    // Update is called once per frame
    void Update()
    {
        CalculateMovement();

    }




}
