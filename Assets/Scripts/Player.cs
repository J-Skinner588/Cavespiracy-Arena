using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public Vector2 targetPosition;
    public GameObject projectile;
    public Vector2 shotPoint;
    public float Cooldown = 0;
    public Slider slider;
    public BasicBoss bossscript;
    public int playerhealth;
    public GameObject bossspawn;

    private void Start()
    {
        bossscript = bossspawn.GetComponent<BasicBoss>();
        playerhealth = 1000;
    }

    void Update()
    {
        if(Cooldown > 0)
        {
            Cooldown -= Time.deltaTime;
        }
        slider.value = Cooldown;

        //Movement

        if (Input.GetMouseButtonDown(0))
        {
            targetPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }

        transform.position = Vector2.MoveTowards(transform.position, targetPosition, Time.deltaTime * 5);

        // Shoot Button

        if (Input.GetMouseButtonDown(1))
        {
            if(Cooldown <= 0)
            {
                Cooldown = 0.5f;
                shotPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Instantiate(projectile, transform.position, transform.rotation);
            }
        }
    }

    void OnCollisionEnter(Collision other)
    {
        Debug.Log(other.gameObject.tag);

        if (other.gameObject.tag == "Boss")
        {
            playerhealth -= bossscript.attackdamage;
            
        }
        if (other.gameObject.tag == "BossProjectile")
        {
            playerhealth -= bossscript.attackdamage;
        }
        else return;
    }
}
