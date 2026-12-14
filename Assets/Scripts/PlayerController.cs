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

    public float currentSpeed;

    private MoveState currentState = MoveState.idle;
    bool isDashing = false;
    public bool canDash = true;
    public float dashTime;
    public float dashSpeed;

    public LayerMask ground;
    public Rigidbody2D rb;
    public float speed;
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

    //Double Jump and slam
    bool canDoubleJump;
    bool slam;
    public float slamScale;

    //Terminal Velocity
    public float maxVSpeed;

    //Coyote Time
    public float coyoteTime;
    public float coyoteDelta; //tracks the amount of time passed after a fall
    bool coyote; //Tracks if coyote time is in the allowed range
    public bool canJump = true; //Tracks if the player has jumped yet so that you can't do multiple jumps because coyote time

    //drift
    float chargeTime;
    public float maxChargeTime;
    public float chargeScalar;
    bool boosted;
    bool charge;
    bool chargeTrigger;

    //Spawn Box
    public GameObject box;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        gravity = -2 * aHeight / (aTime * aTime);
        iJump = 2 * aHeight / aTime;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //The input from the player needs to be determined and then passed in the to the MovementUpdate which should
        //manage the actual movement of the character.
        accelSpeed = maxSpeed / accelTime;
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
                playerInput.x = playerInput.x - speed;
            }
        }
        else
        {
            playerInput.x = 0;
        }
        IsWalking();

        if (charge == true && (Keyboard.current.dKey.isPressed || Keyboard.current.aKey.isPressed))
        {
            chargeTrigger = true;
            charge = false;
        }
        else if (Keyboard.current.dKey.isPressed && Keyboard.current.aKey.isPressed)
        {
            chargeTime += Time.deltaTime;
            if (chargeTime > maxChargeTime)
            {
                chargeTime = maxChargeTime;
            }
            charge = true;
        }
        else
        {   
            MovementUpdate(playerInput);
        }
        GetFacingDirection();
        IsGrounded();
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
            slam = false;
            coyoteDelta = 0;
        }

        if (coyoteTime < coyoteDelta)
        {  
            coyote = false;
            if (coyoteDelta > coyoteTime && !canJump)
            {
                canJump = true;
                canDoubleJump = true;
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
        else if (Keyboard.current.wKey.wasPressedThisFrame && canJump == true && canDoubleJump == true)
        {
            jump = true;
            canDoubleJump = false;
        }
        else if (Keyboard.current.sKey.wasPressedThisFrame && IsGrounded() == false && canDoubleJump == false)
        {
            slam = true;
        }

        if (Keyboard.current.semicolonKey.wasPressedThisFrame && canDash)
        {
            isDashing = true;
        }
        
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            SpawnBox(transform.position);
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
        currentSpeed = currentVelocity.x;
    }

    public float GetCurrentSpeed()
    {
        return currentSpeed;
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

        if (currentVelocity.y < maxVSpeed && slam == false)
        {
            currentVelocity.y = maxVSpeed;
        }

        if (jump)
        {
            currentVelocity.y += iJump;
            jump = false;
        }

        if (slam)
        {
            currentVelocity.y -= slamScale;
        }

        if (chargeTrigger)
        {
            currentVelocity.x = ChargeBoost(currentVelocity).x;
            chargeTrigger = false;
        }
        return currentVelocity;
    }

    private Vector2 ChargeBoost(Vector2 currentVelocity)
    {
        if (lastDirection == FacingDirection.right)
        {
            currentVelocity.x -= chargeScalar * chargeTime;
        }
        else if (lastDirection == FacingDirection.left)
        {
            currentVelocity.x += chargeScalar * chargeTime;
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

    public void SpawnBox(Vector2 position)
    {
        if (lastDirection == FacingDirection.right)
        {
            position.x += 2;
        }
        else
        {
            position.x -= 2;
        }
            position.y += 0.4f;
        GameObject newBox = Instantiate(box, position, transform.rotation);
    }
}
