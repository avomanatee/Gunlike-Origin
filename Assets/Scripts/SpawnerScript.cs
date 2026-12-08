using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerScript : MonoBehaviour
{
    [SerializeField] List<GameObject> Items = new List<GameObject>();
    private int randNum;
    GameObject item;
    private int loop;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            randNum = Random.Range(0, Items.Count);
            item = Instantiate(Items[randNum], transform.position, transform.rotation);
            
        }
    }

    private void FixedUpdate()
    {
        
    }



}
