using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Playercontrol : MonoBehaviour
{
    //키 입력받으면 좌우 점프. 그 좌표로 캐릭터 옵젝 이동
    [SerializeField] public float movespeed = 30f;
    [SerializeField] public float jumpforce = 50f;
    //[SerializeField] public float climpspeed = 4f;

    private bool isGround = false;
    //private bool isClimbing = false;
    //private bool isTouchladder = false;

    public float moveX;
    public float moveY;

    private Rigidbody2D rb;
    private Collider2D col;
    private Transform playertrf;
    private Animator ani;
    //private SpriteRenderer sr;
    //public Grid targetGrid;


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGround = true;
        }
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGround = true;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGround = false;
        }
    }
    private void Start()
    {
        if (!TryGetComponent<Rigidbody2D>(out rb))
        {
            Debug.Log("Rigidbody TryGetComponent 오류");
            return;
        }
        if (!TryGetComponent<Collider2D>(out col))
        {
            Debug.Log("Collider2D TryGetComponent 오류");
            return;
        }
        if (!TryGetComponent<Transform>(out playertrf))
        {
            Debug.Log("Transform TryGetComponent 오류");
            return;
        }
        if (!TryGetComponent<Animator>(out ani))
        {
            Debug.Log("Animator TryGetComponent 오류");
            return;
        }
        //if (!TryGetComponent<SpriteRenderer>(out sr))
        //{
        //    Debug.Log("SpriteRenderer TryGetComponent 오류");
        //    return;
        //}
    }
    private void Update()
    {

        moveX = Input.GetAxisRaw("Horizontal");
        moveY = Input.GetAxisRaw("Vertical");

        //if(moveX<0)
        //{
        //    sr.flipX = true;
        //}
        //else if(moveX>0)
        //{
        //    sr.flipX = false;
        //}
        if (!ani.GetBool("mining"))
        {
            if (moveX != 0)
            {
                Vector3 currentScale = playertrf.localScale;
                if (moveX > 0)
                {
                    currentScale.x = 1f;
                }
                else if (moveX < 0)
                {
                    currentScale.x = -1f;
                }
                playertrf.localScale = currentScale;
            }
        }

        if (Input.GetKeyDown(KeyCode.W) && isGround)//&& !isClimbing)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpforce);
        }

        //if (isTouchladder && Mathf.Abs(moveY) > 0.1f) //mathf.abs = 절대값 반환 함수
        //{
        //    isClimbing = true;
        //    rb.gravityScale = 0f;
        //}
        //else if (!isTouchladder)
        //{
        //    isClimbing = false;
        //    rb.gravityScale = 1f;
        //}
        //if(Input.GetMouseButtonDown(0)&& targetGrid != null)
        //{
        //    채굴 또는 채잡 메서드
        //}

    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveX * movespeed, rb.linearVelocity.y);

        //if(isClimbing)
        //{
        //    rb.linearVelocity = new Vector2(rb.linearVelocity.x, moveY * climpspeed);
        //}
    }
}
