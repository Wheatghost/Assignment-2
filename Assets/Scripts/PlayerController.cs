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

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        accelSpeed = maxSpeed / accelTime;
    }

    // Update is called once per frame
    void Update()
    {
        //The input from the player needs to be determined and then passed in the to the MovementUpdate which should
        //manage the actual movement of the character.
        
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
        Debug.Log (IsGrounded());
        Debug.Log(transform.position);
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
        rb.linearVelocity = Vector3.right * playerInput.x * maxSpeed;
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
        if(playerInput.x < 0)
        {
            return FacingDirection.left;
        }
        else
        {
            return FacingDirection.right;
        }
    }
}
