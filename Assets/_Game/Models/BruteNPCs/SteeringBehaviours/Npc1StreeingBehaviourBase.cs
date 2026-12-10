using UnityEngine;
using UnityEngine.InputSystem;

public abstract class Npc1SteeringBehaviourBase : MonoBehaviour
{


    public float weight = 1.0f;
    public Vector3 target = Vector3.zero;


    public float mapRange = 50f;


    public abstract Vector3 CalculateForce();

    [HideInInspector]
    public Npc1SteeringAgent steeringAgent;


    public bool useMouseInput = true;
    protected bool wasMousedClicked = false;

    protected bool checkMouseClick = true;


    // Functions to pick spots on the map 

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

    protected void PickRandomSpot()
    {
        float x = Random.Range(-mapRange, mapRange);
        float z = Random.Range(-mapRange, mapRange);
        target = new Vector3(x, transform.position.y, z);
        
    }

}
