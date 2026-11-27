using UnityEngine;

public class MinimapCameraFollow : MonoBehaviour
{
    public Transform target;
    public float height = 30f;
    public bool rotateWithTarget = false;


    void Start()
    {
        if (target == null)
            Debug.LogError("MinimapCameraFollow: Target is not assigned.");

        else
        {
            transform.position = new Vector3(target.position.x, target.position.y + height, target.position.z);
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        transform.position = new Vector3(target.position.x, target.position.y + height, target.position.z);

        if (rotateWithTarget)
            transform.rotation = Quaternion.Euler(90f, target.eulerAngles.y, 0f);
    }

}
