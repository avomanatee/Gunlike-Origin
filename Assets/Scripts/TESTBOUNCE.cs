using UnityEngine;

public class TESTBOUNCE : MonoBehaviour
{
    public Rigidbody2D rb;
    Vector2 direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        direction = new Vector2(1,1);
    }

    // Update is called once per frame
    void Update()
    {
        
        rb.AddForce(direction * 20);
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        direction = Vector2.Reflect(direction, collision.GetContact(0).normal).normalized;
    }
}
