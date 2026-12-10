using UnityEngine;

public class Npc1Seek : Npc1SteeringBehaviourBase
{


    protected Vector3 desiredVelocity;


    

    // Npc1Wander inherits from Npc1Seek, so GetComponent<Npc1Seek>() could return the wander one
    public static Npc1Seek FindOn(GameObject owner)
    {
        foreach (Npc1Seek behaviour in owner.GetComponents<Npc1Seek>())
        {
            if (behaviour.GetType() == typeof(Npc1Seek)) return behaviour;
        }
        return null;
    }


    public override Vector3 CalculateForce()
    {
        CheckMouseInput();
        return SeekTarget();
    }


    // steer towards whatever target is currently set
    protected Vector3 SeekTarget()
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
