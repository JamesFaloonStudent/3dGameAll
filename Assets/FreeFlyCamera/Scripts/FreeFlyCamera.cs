//===========================================================================//
//                       FreeFlyCamera (Version 1.2)                         //
//                        (c) 2019 Sergey Stafeyev                           //
//===========================================================================//

using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class FreeFlyCamera : MonoBehaviour
{
    #region UI

    [Space]

    [SerializeField]
    [Tooltip("Camera rotation by mouse movement is active")]
    private bool _enableRotation = true;

    [SerializeField]
    [Tooltip("Sensitivity of mouse rotation")]
    private float _mouseSense = 0.8f;

    [Space]

    [SerializeField]
    [Tooltip("Camera zooming in/out by 'Mouse Scroll Wheel' is active")]
    private bool _enableTranslation = true;

    [SerializeField]
    [Tooltip("Velocity of camera zooming in/out")]
    private float _translationSpeed = 55f;

    [Space]

    [SerializeField]
    [Tooltip("Camera movement by 'W','A','S','D','Q','E' keys is active")]
    private bool _enableMovement = true;

    [SerializeField]
    [Tooltip("Camera movement speed")]
    private float _movementSpeed = 10f;

    [SerializeField]
    [Tooltip("Speed of the quick camera movement when holding the 'Left Shift' key")]
    private float _boostedSpeed = 50f;

    [SerializeField]
    [Tooltip("Boost speed")]
    private Key _boostSpeed = Key.LeftShift;

    [SerializeField]
    [Tooltip("Move up")]
    private Key _moveUp = Key.E;

    [SerializeField]
    [Tooltip("Move down")]
    private Key _moveDown = Key.Q;

    [Space]

    [SerializeField]
    [Tooltip("Acceleration at camera movement is active")]
    private bool _enableSpeedAcceleration = true;

    [SerializeField]
    [Tooltip("Rate which is applied during camera movement")]
    private float _speedAccelerationFactor = 1.5f;

    [Space]

    [SerializeField]
    [Tooltip("This keypress will move the camera to initialization position")]
    private Key _initPositonButton = Key.R;

    #endregion UI

    private CursorLockMode _wantedMode = CursorLockMode.None;

    private float _currentIncrease = 1;
    private float _currentIncreaseMem = 0;

    private Vector3 _initPosition;
    private Vector3 _initRotation;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (_boostedSpeed < _movementSpeed)
            _boostedSpeed = _movementSpeed;
    }
#endif


    private void Start()
    {
        _initPosition = transform.position;
        _initRotation = transform.eulerAngles;
    }

    // Apply requested cursor state
    private void SetCursorState()
    {
        if (Keyboard.current.escapeKey.isPressed)
        {
            Cursor.lockState = _wantedMode = CursorLockMode.None;
        }

        if (Mouse.current.middleButton.isPressed)
        {
            _wantedMode = CursorLockMode.Locked;
        }

        // Apply cursor state
        Cursor.lockState = _wantedMode;
        // Hide cursor when locking
        Cursor.visible = (CursorLockMode.Locked != _wantedMode);
    }

    private void CalculateCurrentIncrease(bool moving)
    {
        _currentIncrease = Time.deltaTime;

        if (!_enableSpeedAcceleration || _enableSpeedAcceleration && !moving)
        {
            _currentIncreaseMem = 0;
            return;
        }

        _currentIncreaseMem += Time.deltaTime * (_speedAccelerationFactor - 1);
        _currentIncrease = Time.deltaTime + Mathf.Pow(_currentIncreaseMem, 3) * Time.deltaTime;
    }

    private void Update()
    {
        SetCursorState();

        if (Cursor.visible)
            return;

        // Translation
        if (_enableTranslation)
        {
            transform.Translate(Vector3.forward * Mouse.current.scroll.value.y * Time.deltaTime * _translationSpeed);
        }

        // Movement
        if (_enableMovement)
        {
            Vector3 deltaPosition = Vector3.zero;
            float currentSpeed = _movementSpeed;

            if (Keyboard.current[_boostSpeed].isPressed)
                currentSpeed = _boostedSpeed;

            if (Keyboard.current.wKey.isPressed)
                deltaPosition += transform.forward;

            if (Keyboard.current.sKey.isPressed)
                deltaPosition -= transform.forward;

            if (Keyboard.current.aKey.isPressed)
                deltaPosition -= transform.right;

            if (Keyboard.current.dKey.isPressed)
                deltaPosition += transform.right;

            if (Keyboard.current[_moveUp].isPressed)
                    deltaPosition += transform.up;

            if (Keyboard.current[_moveDown].isPressed)
                    deltaPosition -= transform.up;

            // Calc acceleration
            CalculateCurrentIncrease(deltaPosition != Vector3.zero);

            transform.position += deltaPosition * currentSpeed * _currentIncrease;
        }

        // Rotation
        if (_enableRotation)
        {
            float yAxis = Mouse.current.delta.ReadValue().y;
            float xAxis = Mouse.current.delta.ReadValue().x;

            // Pitch
            transform.rotation *= Quaternion.AngleAxis(
                -yAxis * _mouseSense,
                Vector3.right
            );

            // Paw
            transform.rotation = Quaternion.Euler(
                transform.eulerAngles.x,
                transform.eulerAngles.y + xAxis * _mouseSense,
                transform.eulerAngles.z
            );
        }

        // Return to init position
        if (Keyboard.current[_initPositonButton].isPressed)
        {
            transform.position = _initPosition;
            transform.eulerAngles = _initRotation;
        }

    }
}
