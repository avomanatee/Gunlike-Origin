using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashScripty : MonoBehaviour
{
    float timer; 
    // Start is called before the first frame update
    void Start()
    {
        timer = 0.05f;
       
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;

        if (timer < 0f)
        {
            Destroy(gameObject);
        }
    }
}
