using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class viking : MonoBehaviour
{
    public GameObject Spawner;
    public GameObject axeprefab;

    public float axespeed = 5;

    public float attackcooldown;

    public BasicBoss boss;
    
    // Start is called before the first frame update
    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        Spawner = GameObject.FindWithTag("Boss");
        boss = Spawner.GetComponent<BasicBoss>();

        attackcooldown = boss.attackspeed;
    }

    // Update is called once per frame
    void Update()
    {
        if (attackcooldown > 0)
        {
            attackcooldown -= Time.deltaTime;
        }

        if(attackcooldown <= 0)
        {
            Instantiate(axeprefab,transform.position,transform.rotation);
        }
    }
}
