using UnityEngine;

public class Wander : SteeringBehaviourBase
{



    public Vector3 desiredVelocity;

    public float wanderDistance = 2.0f;
    public float wanderRadius = 1.0f;
    public float wanderJitter = 20.0f;

    private Vector3 wanderTarget = Vector3.zero;


    private void Start()
    {
        float theta = (float)Random.value * Mathf.PI * 2;
        wanderTarget = new Vector3(wanderRadius * Mathf.Cos(theta), 0, wanderRadius * Mathf.Sin(theta));
    }





    public override Vector3 CalculateForce()
    {
        float wanderJitterTimeSlice = wanderJitter * Time.deltaTime;
        wanderTarget = wanderTarget + new Vector3(Random.Range(-1.0f, 1.0f) * wanderJitterTimeSlice, 0.0f, Random.Range(-1.0f, 1.0f) * wanderJitterTimeSlice);
        wanderTarget.Normalize();
        wanderTarget *= wanderRadius;


        target = wanderTarget + new Vector3(0, 0, wanderDistance);
        target = steeringAgent.transform.rotation * target + steeringAgent.transform.position;

        CheckMouseInput();
        desiredVelocity = (target - transform.position).normalized;
        desiredVelocity = desiredVelocity * steeringAgent.maxSpeed;
        return (desiredVelocity - steeringAgent.velocity);

    }




    protected virtual void OnDrawGizmos()
    {
        Vector3 circle = transform.rotation * new Vector3(0, 0, wanderDistance) + transform.position;
        DebugExtension.DrawCircle(circle, Vector3.up, Color.green, wanderRadius);
        Debug.DrawLine(transform.position, circle, Color.yellow);
        Debug.DrawLine(transform.position, target, Color.red);
    }



    
}
