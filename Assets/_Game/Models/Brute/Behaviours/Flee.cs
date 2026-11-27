using UnityEngine;

public class Flee : SteeringBehaviourBase
{


    private Vector3 desiredVelocity;
    private bool ShowGizmosArrows = true; 

    public float fleeDistance = 100.0f; // the max distance the agent will flee from the target
    

    






    public override Vector3 CalculateForce()
    {


         Vector3 away = transform.position - FindGoalPosition();
        if (away.magnitude > fleeDistance)
        {
            desiredVelocity = Vector3.zero;
            return -steeringAgent.velocity;
           
        }



        desiredVelocity = (transform.position - FindGoalPosition()).normalized;
        desiredVelocity = desiredVelocity * steeringAgent.maxSpeed;


        
        desiredVelocity = away.normalized * steeringAgent.maxSpeed;
        


        return (desiredVelocity - steeringAgent.velocity);

    }


    private void OnDrawGizmos()
    {
        if (!ShowGizmosArrows)
        {
            return;
        }


        if (steeringAgent != null && ShowGizmosArrows)
        {
            DebugExtension.DebugArrow(transform.position, desiredVelocity, Color.red);
            DebugExtension.DebugArrow(transform.position, steeringAgent.velocity, Color.blue);
        }

        DebugExtension.DrawCircle(FindGoalPosition(), Vector3.up, Color.green, 1.0f);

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
