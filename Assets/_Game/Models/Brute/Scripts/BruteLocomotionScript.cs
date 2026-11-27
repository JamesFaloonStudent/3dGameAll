using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(PlayerInput), typeof(Animator))]
public class BruteLocomotionScript : MonoBehaviour
{


    private Animator animator;
    private CharacterController characterController;

    [SerializeField] private float _speed = 50f;
    [SerializeField] private float _angularDampingTime = 2.5f;
    [SerializeField] private float _deadZone = 10f;
    [SerializeField] private float _gravity = 9.81f;

    [SerializeField] private float _jumpHeight = 1.5f;


    private float _forwards;

    private float _verticalVelocity;

    private bool _isJumping;


    private Vector2 _move;
    private Vector3 _moveDirection;


    readonly int ANIM_MOVE_X = Animator.StringToHash("MoveX");
    readonly int ANIM_MOVE_Z = Animator.StringToHash("MoveZ");

    readonly int ANIM_JUMP = Animator.StringToHash("Jump");
    readonly int ANIM_IS_GROUNDED = Animator.StringToHash("IsGrounded");



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() 
    {
        animator = GetComponent<Animator>();
        characterController = GetComponent<CharacterController>();
    }



    void OnMove(InputValue value) => _move = value.Get<Vector2>();


    // camera.main.transform allows you to move in realtion to the camera's position and rotation.
    Vector3 CalculateDirection(Vector3 direction)
    {
        

        if (_move.y > 0f)
        {
            direction += Camera.main.transform.forward; // forwards 
            _forwards = 1;
        }


        if (_move.y < 0f)
        {
            direction -= Camera.main.transform.forward; // backwards 
            _forwards = -1;
        }


        if (_move.x > 0f) direction += Camera.main.transform.right; // right 
        if (_move.x < 0f) direction -= Camera.main.transform.right; // left 

        // flatten the direction vector to prevent moving up/down
        direction.y = 0.0f;
        direction.Normalize();

        direction *= _speed;


        return direction;

    }


    Vector3 CalculateAngle(Vector3 direction)
    {

        // guard clause if there is no input means no direction to face 
        if (direction == Vector3.zero) return direction;


       float angle = Vector3.Angle(transform.forward, direction);

       if (_forwards >= 0)
        {
            if (Mathf.Abs(angle) <=_deadZone)
            {
                transform.LookAt(transform.position + direction);

            }
            else
            {
                transform.rotation = Quaternion.Lerp(transform.rotation, 
                Quaternion.LookRotation(direction),
                 Time.deltaTime * _angularDampingTime);
            }
        }

        return direction;
    }



    void CalculateGravity()
    {
        if (characterController.isGrounded && _verticalVelocity < 0f)
        {
            _verticalVelocity = -2f;
        }
        else
        {
            _verticalVelocity -= _gravity * Time.deltaTime;
        }
    }



    void OnJump(InputValue value)
    {
        if (value.isPressed && characterController.isGrounded)
        {
            _isJumping = true;
            animator.SetTrigger(ANIM_JUMP);
            
        }
    }


    // a animation event callback 
    public void AddJumpForce(float jumpForce)
    {
        _verticalVelocity = Mathf.Sqrt(_jumpHeight * 2f * _gravity);
    }



   



    private void OnAnimatorMove()
    {
        // if the game is paused the animator will not update 
        if (Time.deltaTime <= 0f) return;

        Vector3 animationVelocity = animator.deltaPosition / Time.deltaTime;

        Vector3 velocity = _moveDirection * animationVelocity.magnitude;
        velocity.y = _verticalVelocity;

        characterController.Move(velocity * Time.deltaTime);
    }

     
    // Update is called once per frame
    void Update()
    {
        Vector3 direction = Vector3.zero;
        _forwards = 0;

        direction = CalculateDirection(direction);

        direction = CalculateAngle(direction);


        CalculateGravity();


        if (_isJumping && characterController.isGrounded && _verticalVelocity < 0f)
        {
            _isJumping = false;
        }

        _moveDirection = direction.normalized; 

        // use both bleed tree parameters to control the movement of the character 
        Vector3 local = transform.InverseTransformDirection(direction);

        animator.SetFloat(ANIM_MOVE_X, local.x, 0.1f, Time.deltaTime);
        animator.SetFloat(ANIM_MOVE_Z, local.z, 0.1f, Time.deltaTime);
        animator.SetBool(ANIM_IS_GROUNDED, characterController.isGrounded);






        
    }
}
