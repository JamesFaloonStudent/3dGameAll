using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(Animator))]
public class Npc1SteeringAgent : MonoBehaviour
{
    public float mass = 1.0f;
    public float maxSpeed = 10.0f;
    public float maxForce = 10.0f;


    public Vector3 velocity = Vector3.zero;



    public List<Npc1SteeringBehaviourBase> steeringBehaviours = new List<Npc1SteeringBehaviourBase>();

    public float angularDampingTime = 5.0f;
    public float deadZone = 10.0f;


    public bool reachedGoal = false;


    public bool useRootMotion = true;

    public bool useGravity = true;

    private Animator animator;
    private CharacterController characterController;


    readonly int ANIM_MOVE_X = Animator.StringToHash("MoveX");
    readonly int ANIM_MOVE_Z = Animator.StringToHash("MoveZ");




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            useRootMotion = false;

        }


        characterController = GetComponent<CharacterController>();


        steeringBehaviours.AddRange(GetComponentsInChildren<Npc1SteeringBehaviourBase>());
        foreach (Npc1SteeringBehaviourBase behaviour in steeringBehaviours)
        {
            behaviour.steeringAgent = this;
        }

    }



    public Vector3 CalculateSteeringForce()
    {
        Vector3 totalForce = Vector3.zero;
        foreach (Npc1SteeringBehaviourBase behaviour in steeringBehaviours)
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
                animator.SetFloat(ANIM_MOVE_X, 0.0f, 0.1f, Time.deltaTime);
                animator.SetFloat(ANIM_MOVE_Z, 0.0f, 0.1f, Time.deltaTime);
            }
        }


        else
        {
            Vector3 acceleration = steeringForce / mass;
            velocity = velocity + (acceleration * Time.deltaTime);
            velocity = Vector3.ClampMagnitude(velocity, maxSpeed);


            if (animator != null)
            {
                // blend tree runs from -1 to 1, so scale the local velocity by maxSpeed
                Vector3 local = transform.InverseTransformDirection(velocity / maxSpeed);

                animator.SetFloat(ANIM_MOVE_X, local.x, 0.1f, Time.deltaTime);
                animator.SetFloat(ANIM_MOVE_Z, local.z, 0.1f, Time.deltaTime);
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
