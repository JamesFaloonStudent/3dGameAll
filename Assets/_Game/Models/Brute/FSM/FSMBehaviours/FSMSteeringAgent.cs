using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(Animator))]
public class FSMSteeringAgent : MonoBehaviour
{

    public float mass = 1.0f;
    public float maxSpeed = 10.0f;
    public float maxForce = 10.0f;


    public Vector3 velocity = Vector3.zero;


    public List<FSMSteeringBehaviourBase> steeringBehaviours = new List<FSMSteeringBehaviourBase>();

    public float angularDampingTime = 5.0f;
    public float deadZone = 10.0f;


    public bool reachedGoal = false;


    public bool useRootMotion = true;

    public bool useGravity = true;

    private Animator animator;
    private CharacterController characterController;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            useRootMotion = false;

        }


        characterController = GetComponent<CharacterController>();

        steeringBehaviours.AddRange(GetComponentsInChildren<FSMSteeringBehaviourBase>());
        foreach (FSMSteeringBehaviourBase behaviour in steeringBehaviours)
        {
            behaviour.steeringAgent = this;
        }

    }



    public Vector3 CalculateSteeringForce()
    {
        Vector3 totalForce = Vector3.zero;
        foreach (FSMSteeringBehaviourBase behaviour in steeringBehaviours)
        {
            if (behaviour.enabled)
            {
                totalForce = totalForce + (behaviour.CalculateForce() * behaviour.weight);
                totalForce = Vector3.ClampMagnitude(totalForce, maxForce);

            }
        }

        return totalForce;
    }


    private void OnAnimatorMove()
    {
        if (Time.deltaTime > 0.0f && useRootMotion == true)
        {
            Vector3 animationVelocity = animator.deltaPosition / Time.deltaTime;
            if (characterController != null)
            {
                characterController.Move((transform.forward * animationVelocity.magnitude) * Time.deltaTime);
            }
            else
            {
                transform.position += (transform.forward * animationVelocity.magnitude) * Time.deltaTime;
            }
            if (useGravity == true)
            {
                characterController.Move(Physics.gravity * Time.deltaTime);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 steeringForce = CalculateSteeringForce();

        if (reachedGoal == true)
        {
            velocity = Vector3.zero;
            if (animator != null)
            {
                animator.SetFloat("MoveX", 0.0f);
                animator.SetFloat("MoveZ", 0.0f);
            }
        }


        else
        {
            Vector3 acceleration = steeringForce / mass;
            velocity = velocity + (acceleration * Time.deltaTime);
            velocity = Vector3.ClampMagnitude(velocity, maxSpeed);


            float speed = velocity.magnitude;
            if (animator != null)
            {
                // Locomotion blend tree is driven by MoveX/MoveZ (forward walk at MoveZ = 1)
                animator.SetFloat("MoveX", 0.0f);
                animator.SetFloat("MoveZ", speed / maxSpeed);
            }
        }


        if (velocity.magnitude > 0.0f)
        {
            Vector3 vector3 = new Vector3(velocity.x, 0.0f, velocity.z);
            float angle = Vector3.Angle(transform.forward, vector3);
            if (Math.Abs(angle) <= deadZone)
            {
                transform.LookAt(transform.position + vector3);
            }
            else
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(vector3), Time.deltaTime * angularDampingTime);
            }

        }



    }
}
