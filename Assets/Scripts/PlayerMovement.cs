using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;

    float xInput;
    public float speed = 5f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        HorizontalMovement();
        if(xInput < 0)
        {
            spriteRenderer.flipX = false;
        }

        else if(xInput > 0)
        {
            spriteRenderer.flipX = true;
        }
    }

    void HorizontalMovement()
    {
        xInput = Input.GetAxis("Horizontal");

        rb.linearVelocity = new Vector2(xInput * speed, rb.linearVelocity.y);
    }
}
