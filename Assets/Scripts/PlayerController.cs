using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public enum FacingDirection
    {
        left, right
    }
    public LayerMask ground;
    public Rigidbody2D rb;
    public int speed;
    public float accelTime;
    private float accelSpeed;
    public float maxSpeed;
    public Vector2 playerInput = new Vector2();

    //gravity stuff
    float iJump;
    public float aHeight;
    public float aTime =1;
    float gravity;
    bool jump = false;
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
        if (Keyboard.current.wKey.wasPressedThisFrame && IsGrounded() == true)
        {
            jump = true;
        }
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        //Vector2 newVelocity = rb.linearVelocity;
        /*if (playerInput.x!=0)
        {
            newVelocity += playerInput.x * Vector2.right * accelSpeed * Time.deltaTime;
        }
        rb.linearVelocity = Vector3.right * playerInput.x*maxSpeed;
        rb.linearVelocity = newVelocity;*/

        //jumping and gravity work fine now but lateral movement no longer works

        Vector2 currentVelocity = rb.linearVelocity;
        currentVelocity.x =  playerInput.x * maxSpeed;
        currentVelocity.y += gravity * Time.deltaTime;

        if (jump)
        {
            currentVelocity.y += iJump;
            jump = false;
        }
        rb.linearVelocity = currentVelocity;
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
        return Physics2D.Raycast(transform.position, Vector2.down, 1f, ground);
    }

    public FacingDirection GetFacingDirection()
    {
        if (playerInput.x < 0)
        {
            return FacingDirection.left;
        }
        else
        {
            return FacingDirection.right;
        }
    }
}
