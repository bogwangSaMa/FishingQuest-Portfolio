using UnityEngine;

public class NPCMover : MonoBehaviour
{
    public float moveSpeed = 1.5f;
    public float decisionInterval = 2f;

    private float timer;
    private int moveDir = 0;
    private bool isWalking = false;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sr;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        DecideNextMove();
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            DecideNextMove();
        }

        // 애니메이션 상태 기반으로만 이동
        if (isWalking)
        {
            rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }

        // 시각적 처리
        animator.SetBool("isWalking", isWalking);
        if (moveDir != 0)
            sr.flipX = moveDir < 0;
    }

    void DecideNextMove()
    {
        timer = decisionInterval;

        int[] choices = { -1, 0, 1 };
        moveDir = choices[Random.Range(0, choices.Length)];
        isWalking = moveDir != 0;
    }
}
