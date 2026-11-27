using UnityEngine;

public class Seek : SteeringBehaviourBase
{


    protected Vector3 desiredVelocity;

    public override Vector3 CalculateForce()
    {
        desiredVelocity = (FindGoalPosition() - transform.position).normalized;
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


        DebugExtension.DebugPoint( FindGoalPosition(), Color.green);
    }




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
