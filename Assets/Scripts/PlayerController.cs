using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    public enum FacingDirection
    {
        left, right
    }

    public enum MoveState
    {
        idle, walking, jumping, move
    }
    private MoveState currentState = MoveState.idle;
    bool isDashing = false;
    public bool canDash = true;
    public float dashTime;
    public float dashSpeed;

    public LayerMask ground;
    public Rigidbody2D rb;
    public int speed;
    public float accelTime;
    private float accelSpeed;
    public float maxSpeed;
    public float decelerationTime;
    public Vector2 playerInput = new Vector2();
    public float groundDistance;

    FacingDirection lastDirection = FacingDirection.right;

    //gravity stuff
    float iJump;
    public float aHeight;
    public float aTime =1;
    float gravity;
    bool jump = false;

    //Terminal Velocity
    public float maxVSpeed;

    //Coyote Time
    public float coyoteTime;
    public float coyoteDelta; //tracks the amount of time passed after a fall
    bool coyote; //Tracks if coyote time is in the allowed range
    public bool canJump = true; //Tracks if the player has jumped yet so that you can't do multiple jumps because coyote time
   

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //The input from the player needs to be determined and then passed in the to the MovementUpdate which should
        //manage the actual movement of the character.
        accelSpeed = maxSpeed / accelTime;
        gravity = -2 * aHeight / ((aTime) * (aTime));
        iJump = 2 * aHeight / aTime;
       
        if (Keyboard.current.dKey.isPressed)
        {
            if (playerInput.x < maxSpeed)
            {
                //right
                playerInput.x = playerInput.x + speed;
            }
        }
        else if (Keyboard.current.aKey.isPressed)
        {
            if (playerInput.x > maxSpeed * -1)
            {
                playerInput.x= playerInput.x - speed;
            }
        }
        else
        {
            playerInput.x = 0;
        }
        IsWalking();
        GetFacingDirection();
        MovementUpdate(playerInput);
        IsGrounded();

        //gravity works but is weirdly slow
        /*rb.linearVelocity += new Vector2 (0, gravity) *Time.deltaTime;*/
        //jumping works but doesn't work consitently and also doesn't function in the expected way
    }

    void Update()
    {
        if (IsGrounded() == false)
        {

            coyoteDelta += Time.deltaTime;
        }
        else
        {
            canDash = true;
            coyoteDelta = 0;
        }

        if (coyoteTime < coyoteDelta)
        {  
            coyote = false;
            if (coyoteDelta > coyoteTime && !canJump)
            {
                canJump = true;
            }
        }
        else
        {
            coyote = true;
        }

        if (Keyboard.current.wKey.wasPressedThisFrame  && coyote == true && canJump == true)
        {
            jump = true;
            canJump = false;
        }

        if (Keyboard.current.semicolonKey.wasPressedThisFrame && canDash)
        {
            isDashing = true;
        }
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        //Vector2 newVelocity = rb.linearVelocity;
        Vector2 currentVelocity = rb.linearVelocity;
        if (isDashing)
        {
            canDash = false;
            currentVelocity = DashUpdate(currentVelocity);
            isDashing = false;
        }
        else
        {
            currentVelocity = WalkUpdate(currentVelocity);
        }
        rb.linearVelocity = currentVelocity;
    }

    private Vector2 DashUpdate (Vector2 currentVelocity)
    {
        if (lastDirection == FacingDirection.right)
        {
            currentVelocity.x = dashSpeed;
        }
        else if (lastDirection == FacingDirection.left)
        {
            currentVelocity.x = -dashSpeed;
        }
        
        return currentVelocity;
    }

    private Vector2 WalkUpdate(Vector2 currentVelocity)
    {
        if (playerInput.x != 0)
        {
            currentVelocity.x += playerInput.x * accelSpeed * Time.deltaTime;
        }
        else
        {
            //player is not pressing keys so slow down
            float deltaX = Mathf.Sign(currentVelocity.x) * decelerationTime * Time.deltaTime;

            if (Mathf.Abs(deltaX) > Mathf.Abs(currentVelocity.x))
            {
                currentVelocity.x = 0;
            }
            else
            {
                currentVelocity.x -= deltaX;
            }
        }

        if (Mathf.Abs(currentVelocity.x) > maxSpeed)
        {
            currentVelocity.x = maxSpeed * Mathf.Sign(currentVelocity.x);
        }

        //currentVelocity.x =  playerInput.x * maxSpeed;
        currentVelocity.y += gravity * Time.deltaTime;

        if (currentVelocity.y < maxVSpeed)
        {
            currentVelocity.y = maxVSpeed;
        }

        if (jump)
        {
            currentVelocity.y += iJump;
            jump = false;
        }
        return currentVelocity;
    }
    public bool IsWalking()
    {
        if(playerInput.x == 0)
        { 
            return false;
        }
        else
        {
            return true;
        }
    }
    public bool IsGrounded()
    {
        return Physics2D.Raycast(transform.position, Vector2.down, groundDistance, ground);
    }

    public FacingDirection GetFacingDirection()
    {
        if (playerInput.x < 0)
        {
            lastDirection = FacingDirection.left;
        }
        else if (playerInput.x > 0)
        {
            lastDirection = FacingDirection.right;
        }
        return lastDirection;
    }
}
