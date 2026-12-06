using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using System.Linq;
[RequireComponent(typeof(NavMeshAgent), typeof(Animator))]
public class Lab6NavMeshMoving : MonoBehaviour
{

    private NavMeshAgent agent;
    private Animator animator;


    private float angle = 0.0f;

    
    private List<Vector3> _waypoints = new List<Vector3>();

    private string waypointTag = "Waypoint";
 

    private int currentWaypoint = 0;


    [SerializeField]
    private float arriveThreshold = 0.5f;

    [SerializeField] private float sampleRadius = 2.0f;





    [SerializeField]
    private float angularDampeingTime = 5.0f;
    [SerializeField]
    private float deadZone = 10.0f;

    private readonly int MoveXHashCode = Animator.StringToHash("MoveX");
    private readonly int MoveZHashCode = Animator.StringToHash("MoveZ");



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {

        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

         _waypoints = GameObject.FindGameObjectsWithTag(waypointTag)
            .OrderBy(go => go.name)
            .Select(go => go.transform.position)
            .ToList();

        



    }



    // Starts the route again from the first waypoint
    public void StartMoving()
    {
        agent.isStopped = false;
        currentWaypoint = 0;
        if (_waypoints.Count > 0) GoTo(currentWaypoint);
    }


    // Returns true once the LAST waypoint has been reached
    public bool UpdateMoving()
    {
        if (_waypoints.Count == 0) return true;
        if (!HasArrived()) return false;

        // Move on to the next reachable waypoint (skips unreachable ones)
        while (++currentWaypoint < _waypoints.Count)
        {
            if (GoTo(currentWaypoint)) return false;
        }

        return true;
    }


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






    // Update is called once per frame
    void Update()
    {
        CalculateMovement();
    }
}
