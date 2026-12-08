using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBulScript : MonoBehaviour
{
    public int bulSpd;
    public int bulDmg;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //transform.position += transform.right * bulSpd * Time.deltaTime;
    }
        



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //collision.gameObject.GetComponent<HealthScript>().TakeDamage(bulDmg);
            Debug.Log("Hit");
            //Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("KillZone"))
        {
            Destroy(gameObject);
        }
    }
}
