using UnityEngine;

public class FSMSeek : FSMSteeringBehaviourBase
{


    protected Vector3 desiredVelocity;

     public float seekRadius = 20f;



     public bool HasReachedTarget()
    {
        Vector3 offset = target - transform.position;
        offset.y = 0;                                    // ignore height
        return offset.sqrMagnitude <= arrivalDistance * arrivalDistance;
    }



    // Picks a new destination each time this behaviour is switched on
    void OnEnable()
    {
        target = GetRandomPointInCircle(seekRadius);
    }

    

    public void StartSeeking()
    {
        enabled = true;
    }

    public float arrivalDistance = 1.0f;


    // True once the character is within arrivalDistance of the seek point
    public bool UpdateSeeking()
    {
        bool reached = HasReachedTarget();

        if (reached)
        {
            Debug.Log("Reached the seek point");
        }

        return reached;
    }


    public void StopSeeking()
    {
        enabled = false;
    } 
    


    // Random point on the ground plane, up to radius away from the object tagged Origin
    public Vector3 GetRandomPointInCircle(float radius)
    {
        Vector3 origin = GameObject.FindGameObjectWithTag("Origin").transform.position;
        Vector2 offset = Random.insideUnitCircle * radius;
        return new Vector3(origin.x + offset.x, transform.position.y, origin.z + offset.y);
    }


    public override Vector3 CalculateForce()
    {
        desiredVelocity = (target - transform.position).normalized;
        desiredVelocity = desiredVelocity * steeringAgent.maxSpeed;
        return (desiredVelocity - steeringAgent.velocity);
    }


    protected virtual void OnDrawGizmos()
    {
        if (steeringAgent != null)
        {
              
            DebugExtension.DebugArrow(transform.position, desiredVelocity, Color.red);
            DebugExtension.DebugArrow(transform.position, steeringAgent.velocity, Color.blue);
        }


        DebugExtension.DebugPoint(target, Color.green);
    }
}
