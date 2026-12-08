using System.Collections;
using System.Collections.Generic;
using TMPro.EditorUtilities;
using Unity.Burst;
using UnityEngine;

public class UziBossScript : MonoBehaviour
{
    public GameObject player;
    public int bulAcc;
    public GameObject muzzleFlash;
    public GameObject barrelHardPoint;
    public GameObject bullet;
    public int dmg;
    float timer;
    public GameObject movePoints;
    Transform currentPoint;
    public int speed;
    public float Distance;
    public int burst;
    bool doneShooting;
    bool canShoot;
    public int phase;
    float angle;


    // Start is called before the first frame update
    void Start()
    {
        doneShooting = true;
        player = GameObject.Find("Player");
        timer = 1;
        movePoints = GameObject.Find("MovePoints");
        currentPoint = movePoints.transform.GetChild(0);
    }

    // Update is called once per frame
    void Update()
    {
        Distance = Vector2.Distance(transform.position, currentPoint.position);
        timer -= Time.deltaTime;
        lookAt();
        Case();


    }

    void Case()
    {
        switch (gameObject.GetComponent<HealthScript>().curHealth)
        {
            case (>= 501):
                Vector3 target = player.transform.position;

                if (canShoot && doneShooting && timer <= 0)
                {
                    StartCoroutine(shoot(0.07f));
                    canShoot = false;

                }

                StartCoroutine(move(20));
                break;

            case (<= 500):

                Debug.Log("gub");
                break;

        }
    }

    IEnumerator shoot(float waitTime)
    {
        doneShooting = false;
        for (int i = 0; i < burst; i++)
        {
            float inaccuracy = Random.Range(-bulAcc, bulAcc);
            //Debug.Log(timer);
            GameObject _muzzleFlash = Instantiate(muzzleFlash, barrelHardPoint.transform.position, barrelHardPoint.transform.rotation);
            _muzzleFlash.transform.SetParent(barrelHardPoint.transform);
            GameObject bul = Instantiate(bullet, barrelHardPoint.transform.position, barrelHardPoint.transform.rotation);
            bul.transform.rotation = Quaternion.Euler(transform.rotation.x,transform.rotation.y, (inaccuracy + 180));
            yield return new WaitForSeconds(waitTime);
        }
        doneShooting = true;
        timer = 3;
    }

    IEnumerator move(float waitTime)
    {
        if (Distance < 0.25f)
        {

            int ranNum = Random.Range(0, movePoints.transform.childCount - 1);
            currentPoint = movePoints.transform.GetChild(ranNum);
            canShoot = true;
            yield return new WaitForSeconds(waitTime);
        }

            transform.position = Vector2.MoveTowards(transform.position, currentPoint.position, speed * Time.deltaTime);
        
    }

    void lookAt()
    {
        Vector3 dir = player.transform.position - transform.position;
        angle = Vector3.Angle(transform.right, dir);

        Quaternion.AngleAxis(angle, Vector3.forward);

    }
}
