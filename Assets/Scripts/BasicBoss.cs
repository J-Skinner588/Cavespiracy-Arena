using System.Collections;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class BasicBoss : MonoBehaviour
{
    public int movespeed;
    public int attackspeed;
    public int attackdamage;
    public float maxhealth;
    public float damageresist;
    public int damage;
    public float hitdamage;
    public string nan;
    public string adj;
    float tothlth;

    public Slider slider; // health Bar
    public TMPro.TextMeshProUGUI text; // Health Text

    public GameObject viking;
    public GameObject Mineman;
    public GameObject FireLine;
    public GameObject Dashman;


    private static string[] nam1 = { "Steve", "Ricardo", "Joe" };
    private static string[] adj1 = { "Fierce", "God", "Crippled" };

    // Start is called before the first frame update
    void Start()
    {
        damage = 100;

        int BossType = Random.Range(1, 5);

        if( BossType == 1 )
        {
            Viking();
            Debug.Log("Viking");
        }
        else if( BossType == 2 )
        {
            MineDropper();
            Debug.Log("Mine Dropper");
        }
        else if (BossType == 3)
        {
            Dash();
            Debug.Log("Dash Attack");
        }
        else if (BossType == 4) 
        {
            FireWall();
            Debug.Log("Fire Line Attack");
        }
        slider.maxValue = maxhealth;
        slider.value = maxhealth;
        tothlth = maxhealth;

        nan = nam1[Random.Range(0, nam1.Length)];

        adj = adj1[Random.Range(0, adj1.Length)];
    }

    // Update is called once per frame
    void Update()
    {
        maxhealth = maxhealth.ConvertTo<int>();
        text.text = maxhealth + "/" + tothlth;
    }

    // Take Damage if shot
    void OnCollisionEnter(Collision other)
    {
        Debug.Log(other.gameObject.tag);

        if (other.gameObject.tag == "Projectile")
        {
            maxhealth -= hitdamage;
            slider.value = maxhealth;
        }
        else return;
    }

    // Gain Attributes
    public void Viking()
    {
        movespeed = 5;
        attackspeed = 3;
        attackdamage = 5;
        damageresist = 3;
        maxhealth = 1000;

        hitdamage = damage / damageresist;

        viking = Instantiate(viking, transform.position, Quaternion.identity) as GameObject;
    }
    public void MineDropper()
    {
        movespeed = 10;
        attackspeed = 5;
        attackdamage = 8;
        damageresist = 5;
        maxhealth = 500;
        
        hitdamage = damage / damageresist;

        Mineman = Instantiate(Mineman, transform.position, Quaternion.identity) as GameObject;
    }
    public void Dash()
    {
        movespeed = 6;
        attackspeed = 4;
        attackdamage = 8;
        damageresist = 0.5f;
        maxhealth = 2000;

        hitdamage = damage / damageresist;
       
        Dashman = Instantiate(Dashman, transform.position, Quaternion.identity) as GameObject;

    }
    public void FireWall()
    {
        movespeed = 3;
        attackspeed = 3;
        attackdamage = 10;
        damageresist = 2;
        maxhealth = 1500;

        hitdamage = damage / damageresist;

        FireLine = Instantiate(FireLine, transform.position, Quaternion.identity) as GameObject;

    }
}
