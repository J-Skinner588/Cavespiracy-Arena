using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformerController : MonoBehaviour
{
    public float moveSpeed;
    public float jumpForce;

    private Rigidbody2D rb;

    private Animator anim;

    // Start is called before the first frame update
    private void Start()
    { 
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        anim.SetInteger("walking", 1);
    }

    // Update is called one per frame
    private void Update()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        transform.position += new Vector3(moveInput, 0, 0) * moveSpeed * Time.deltaTime;

        if(Input.GetKeyDown(KeyCode.A))
        {
            anim.SetInteger("Walking", 2);
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            anim.SetInteger("Walking", 3);
        }

        if (Input.GetKeyDown(KeyCode.W) && Mathf.Abs(rb.velocity.y) < 0.001f)      
        {
            rb.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
            anim.SetInteger("Walking", 4);
        }
    }
}
