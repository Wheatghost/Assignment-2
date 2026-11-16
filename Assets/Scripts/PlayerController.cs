using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public enum FacingDirection
    {
        left, right
    }
    public Rigidbody2D rb;
    public int speed;
    public int accelTime;
    public int maxSpeed;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //The input from the player needs to be determined and then passed in the to the MovementUpdate which should
        //manage the actual movement of the character.
        Vector2 playerInput = new Vector2();
        if (Keyboard.current.dKey.isPressed)
        {
            if (playerInput.x < maxSpeed)
            {
                //right
                playerInput.x++;
            }
        }
        if (Keyboard.current.aKey.isPressed)
        {
            if (playerInput.x > maxSpeed * -1)
            {
                playerInput.x--;
            }
        }
        MovementUpdate(playerInput);
    }

    private void MovementUpdate(Vector2 playerInput)
    { 
         rb.linearVelocity = Vector3.right * playerInput.x;
    }

    public bool IsWalking()
    {
        return false;
    }
    public bool IsGrounded()
    {
        return true;
    }

    public FacingDirection GetFacingDirection()
    {
        return FacingDirection.left;
    }
}
