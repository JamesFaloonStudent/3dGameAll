using UnityEngine;


public class FSMWander : FSMSteeringBehaviourBase
{



    public Vector3 desiredVelocity;

    [Header("Wander Settings")]

    public float arrivalDistance = 1.0f;


    [Header("Map Settings")]
    public float mapRange = 50f;

    [Header("Bounds Settings")]

    public float maxWanderDistance = 10f;

    private Vector3 origin;

    public Vector3 Origin => origin; 



    public void Awake()
    {
        steeringAgent = GetComponent<FSMSteeringAgent>();
        origin = GameObject.FindGameObjectWithTag("Origin").transform.position;
    }

    private void Start()
    {
        PickRandomSpot();
    }


    // Picks any random spot within mapRange of the Origin, walkable or not
    public void PickRandomSpot()
    {
        float x = Random.Range(-mapRange, mapRange);
        float z = Random.Range(-mapRange, mapRange);
        target = new Vector3(origin.x + x, transform.position.y, origin.z + z);
    }


    // Picks a new spot once the current one has been reached
    public void CheckReachedSpot()
    {
        Vector3 offset = target - transform.position;
        offset.y = 0;                                    // ignore height

        if (offset.sqrMagnitude <= arrivalDistance * arrivalDistance)
        {
            PickRandomSpot();
        }
    }


    public void StartWandering()
    {
        enabled = true;
    }

    // Without this the agent keeps coasting on its last velocity
    private void OnDisable()
    {
        if (steeringAgent != null)
        {
            steeringAgent.velocity = Vector3.zero;
        }
    }


    public bool UpdateWandering()
    {
       return !IsTooFarFromOrigin();
    }


    public void StopWandering()
    {
        enabled = false;
    }



    public bool IsTooFarFromOrigin()
    {
        Vector3 offset = transform.position - origin;
        offset.y = 0;                                    // ignore height
        return offset.sqrMagnitude > maxWanderDistance * maxWanderDistance;
    }

    public override Vector3 CalculateForce()
    {
        CheckReachedSpot();

        CheckMouseInput();
        desiredVelocity = Vector3.ProjectOnPlane(target - transform.position, Vector3.up).normalized;
        desiredVelocity = desiredVelocity * steeringAgent.maxSpeed;
        return (desiredVelocity - steeringAgent.velocity);

    }




    protected virtual void OnDrawGizmos()
    {
        DebugExtension.DrawCircle(target, Vector3.up, Color.green, arrivalDistance);
        Debug.DrawLine(transform.position, target, Color.red);
    }



    
}
