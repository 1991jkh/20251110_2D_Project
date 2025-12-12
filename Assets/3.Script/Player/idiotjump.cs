using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class idiotjump : MonoBehaviour
{
    [SerializeField] public float jumpgravityScale = 10f;
    [SerializeField] public float fallgravityScale = 30f;


    private Rigidbody2D rb;

    private void Start()
    {
        if (!TryGetComponent<Rigidbody2D>(out rb))
        {
            Debug.Log("idiotjump.cs Rigidbody2D component 404notfound");
        }
        rb.gravityScale = jumpgravityScale;
    }
    private void FixedUpdate()
    {
        float verticalVelocity = rb.linearVelocity.y;

        if (verticalVelocity < 0)
        {
            rb.gravityScale = fallgravityScale;
        }
        else if (verticalVelocity > 0 && !Input.GetKey(KeyCode.W))
        {
            rb.gravityScale = fallgravityScale;
        }
        else
        {
            rb.gravityScale = jumpgravityScale;
        }
    }
}
