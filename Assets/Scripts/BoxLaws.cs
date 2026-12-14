using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.WSA;

public class BoxLaws : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public PlayerController playerController;
    public float maxLifeSpan;
    float time;
    public float mass;
    float speed;
    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
        if (time > maxLifeSpan)
        {
            Destroy(gameObject);
        }
        //speed = PlayerController.GetCurrentSpeed();
        speed = 10;
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.name == ("Player"))
        {
            if (speed > mass)
            {
                Launch(speed);
            }
        }
    }
    private void Launch(float speed)
    {
        if (playerController.GetFacingDirection() == PlayerController.FacingDirection.left)
        {
            rb.linearVelocityX = -2 * speed;
            rb.linearVelocityY = -5 * speed;
        }
        else
        {
            rb.linearVelocityX = 2 * speed;
            rb.linearVelocityY = 5 * speed;
        }        
    }
}
