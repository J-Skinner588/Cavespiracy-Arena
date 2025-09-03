using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Shoot : MonoBehaviour
{
    int Projectilespeed = 5;
    public Vector2 GoHere;
    Vector2 Loc;
    Collider2D Collider;

    // Start is called before the first frame update
    void Start()
    {
        GoHere = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Collider = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Loc = transform.position;
        transform.position = Vector2.MoveTowards(transform.position, GoHere, Time.deltaTime * Projectilespeed);

        if (Loc == GoHere)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision other)
    {
        Debug.Log(other.gameObject.tag);

        if (other.gameObject.tag == "Boss")
        {
            Destroy(gameObject);
        }
        else
        {

        }
    }
}
