using UnityEngine;
using UnityEngine.InputSystem;

public abstract class FSMSteeringBehaviourBase : MonoBehaviour
{


    public float weight = 1.0f;
    public Vector3 target = Vector3.zero;


    public abstract Vector3 CalculateForce();

    [HideInInspector]
    public FSMSteeringAgent steeringAgent;


    public bool useMouseInput = true;
    protected bool wasMousedClicked = false;

    protected bool checkMouseClick = true;
    
    public Vector3 FindGoalPosition()
    {
        return GameObject.FindGameObjectWithTag("Goal").transform.position;
    }



    protected void CheckMouseInput()
    {
        wasMousedClicked = false;
        if (Mouse.current.leftButton.isPressed && useMouseInput && checkMouseClick)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.value);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 100))
            {
                target = hit.point;
                wasMousedClicked = true;
            }
        }

    }
}
