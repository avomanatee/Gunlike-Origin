using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public List<GameObject> Enemies = new List<GameObject>();
    public float spawnDelay;
    float timer;
    public int wave;
    public int spawnToken;
    public float spawnPosition;
    public int spawnPool;
    public bool startSpawns;
    public bool nextWaveTrigger = false;
    // Start is called before the first frame update
    void Start()
    {
        wave = 0;
        startSpawns = false;
    }

    // Update is called once per frame
    void Update()
    {


        Spawn();

        if(Input.GetKeyDown(KeyCode.F))
        {
            wave++;
            waveCheck();
            startSpawns = true;

        }
        if (spawnToken == 0) { startSpawns = false;}

    }

    void Spawn()
    {
 



        if (timer <= 0 && spawnToken > 0 && startSpawns)
        {
            spawnPosition = Random.Range(4.85f, -4.85f);
            GameObject enemy = Instantiate(Enemies[Random.Range(0,spawnPool)], new Vector2(transform.position.x, spawnPosition), transform.rotation);
            spawnToken -= 1;
            timer = spawnDelay;
        }
        else { timer -= Time.deltaTime; }
    }
    
    void waveCheck()
    {
        Debug.Log(wave);
        switch (wave)
        {
            case 1:
                spawnPool = 1;
                spawnToken += 10;
                spawnDelay = 0.5f;
                break;
            case <= 5:
                spawnPool = 2;
                spawnToken += 20;
                break;

            case <= 8:
                spawnPool = 3;
                spawnToken += 30;
                break;

        }
    }
    

}
