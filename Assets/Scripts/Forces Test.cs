using UnityEngine;
using UnityEngine.InputSystem;
public class ForcesTest : MonoBehaviour
{
    public Rigidbody2D rb;
    public float forceMult;

    public enum ProjectileType
    {
        arrow, canonnball, dog, angryBird
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector3 mousePos = Mouse.current.position.ReadValue();
            Vector3 worldMousePos = Camera.main.ScreenToWorldPoint(mousePos);
            worldMousePos.z = 0;

            Vector3 forceDirection = worldMousePos - transform.position;

            rb.AddForce(forceDirection.normalized*forceMult);
        }
    }

    public void SpawnProjectile(ProjectileType type)
    {

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("collision enter");
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        Debug.Log("collision exit");
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        Debug.Log("collision stay");
    }
}
