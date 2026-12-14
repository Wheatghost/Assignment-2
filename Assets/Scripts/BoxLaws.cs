using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.WSA;

public class BoxLaws : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public PlayerController playerController;
    public float maxLifeSpan;
    float time;
    public float speed = 3;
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
        //speed = playerController.playerInput.x;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.name == ("Player"))
        {
                Launch();   
        }
    }
    private void Launch()
    {
        if (speed<=0)
        {
            rb.linearVelocityX = -4 * speed;
            rb.linearVelocityY = -5 * speed;
        }
        else
        {
            rb.linearVelocityX = 4 * speed;
            rb.linearVelocityY = 5 * speed;
        }
    }
}
