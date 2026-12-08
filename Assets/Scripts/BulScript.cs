using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulScript : MonoBehaviour
{
    public int bulSpd;
    public int bulDmg;
    public int bulletPenetration;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.right * bulSpd * Time.deltaTime;
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<HealthScript>().TakeDamage(bulDmg);

            Destroy(gameObject);

            bulletPenetration--;
        }
        if (collision.gameObject.CompareTag("KillZone"))
        {
            Destroy(gameObject);
        }
        
        
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        collision.gameObject.GetComponent<HealthScript>().TakeDamage(bulDmg);
    }
}
