using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using Unity.Profiling.Editor;
using Unity.VisualScripting;
using UnityEngine;
public class PlayerScript : MonoBehaviour
{
    //STATS
    public int bulType;
    public float bulSpd;
    public float bulAcc;
    public float reloadSpd;
    public int maxAmmo;
    public int dmg;
    public float fireRate;
    public float shootTimer;

    //ITEMS
    public int suppressorAmount;
    public int extendedMagAmount;
    public int scopeAmount;


    //GAMEOBJECTS
    public List<GameObject> Bullets;
    public GameObject muzzleFlash;
    public GameObject barrelHardPoint;
    public GameObject Player;
    Vector2 mousePos;
    [SerializeField] Transform pointer;
    // Start is called before the first frame update
    void Start()
    {
        shootTimer = fireRate;
    }

    // Update is called once per frame
    void Update()
    {
        mousePos = Input.mousePosition;
        mousePos = Camera.main.ScreenToWorldPoint(mousePos);
        pointer.position = mousePos;
        
        transform.position = pointer.position;
        if (shootTimer > 0)
        {
            shootTimer -= Time.deltaTime;
        }
        else
        {
            if (Input.GetMouseButton(0))
            {
                switch (shootTimer)
                {
                    case <= 0:
                        shoot();
                        shootTimer = fireRate;
                        break;

                    default:
                        break;
                }
            }
        }
    }


    void shoot()
    {
        float ranNum = Random.Range(1f* -bulAcc, 1f * bulAcc);
        Debug.Log(ranNum);
        switch (suppressorAmount) 
        {
            case 0:
                GameObject mf = Instantiate(muzzleFlash, barrelHardPoint.transform.position, barrelHardPoint.transform.rotation);
                mf.transform.SetParent(barrelHardPoint.transform);
                break;
            default:
                break;

        }
        GameObject bullet = Instantiate(Bullets[bulType], new Vector2(transform.position.x + 0.5f,transform.position.y), new Quaternion(transform.rotation.x, transform.rotation.y, transform.rotation.z+ ranNum , transform.rotation.w));
        bullet.GetComponent<BulScript>().bulDmg = dmg;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log(collision.gameObject);

        Destroy(collision.gameObject);
        


    }
}
