using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class SwitchCinemachineCamera : MonoBehaviour
{
    public CinemachineCamera[] cameras;

    private int currentCameraIndex = 0;

    private InputAction switchCameraAction;

    void Awake()
    {
        // Looks up the "SwitchCamera" action in the "Cameras" map of the project-wide actions
        switchCameraAction = InputSystem.actions.FindAction("Cameras/SwitchCamera", throwIfNotFound: true);
    }

    

    void Start()
    {
        // Give the first camera priority; all cameras stay active so Cinemachine can blend between them
        for (int i = 0; i < cameras.Length; i++)
        {
            cameras[i].Priority = i == currentCameraIndex ? 10 : 0;
        }
    }


    void Update()
    {
        // Check if the "SwitchCamera" action was triggered this frame
        if (switchCameraAction.triggered)
        {
            OnSwitchCamera();
        }
    }

    private void OnSwitchCamera()
    {
        if (cameras.Length == 0) return;

        cameras[currentCameraIndex].Priority = 0;
        currentCameraIndex = (currentCameraIndex + 1) % cameras.Length;
        cameras[currentCameraIndex].Priority = 10;
    }
}
