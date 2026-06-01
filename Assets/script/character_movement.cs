using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines.ExtrusionShapes;
using UnityEngine.UI;

public class character_movement : MonoBehaviour
{
    #region variable_calling
    private Rigidbody2D rb;
    private Collider2D coll;
    private Animator anim;
    private CircleCollider2D circle;

    [SerializeField] private float speed = 8f;
    [SerializeField] private float jumpforce = 10f;
    [SerializeField] private LayerMask ground;
    [SerializeField] private bool isjumping = false;

    [SerializeField] private int hurtforce = 10;
    
    [SerializeField] private int cherries = 0;
    [SerializeField] private int health = 100;
    [SerializeField] private Text Healthtxt;
    [SerializeField] private Text cherrytxt;
    #endregion

    #region finitestatemachine 
    private enum State { idle, running, jumping, falling, Hurt, Crouch};
    private State state = State.idle;
    #endregion
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();
         circle = GetComponent<CircleCollider2D>();

        Healthtxt.text =health.ToString(); 
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.deltaTime != 0)
        {if (state != State.Hurt)
            {
                Movement();
            }

                AnimationState();
            anim.SetInteger("state",(int)state);
        }

        transform.rotation = new Quaternion(0, 0, 0, 0);
    }


    private void Movement()
    {
        float hDirection = Input.GetAxisRaw("Horizontal");
        if (hDirection < 0)
        {
            rb.linearVelocity = new Vector2(-speed, rb.linearVelocityY);
            transform.localScale = new Vector2(-1, 1);

        }
        else if (hDirection > 0)
        {
            rb.linearVelocity = new Vector2(speed, rb.linearVelocityY);
            transform.localScale = new Vector2(1, 1);
        }
        else if (Input.GetButtonUp("Horizontal") && isjumping == false)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocityY);
        }
        if (Input.GetButtonDown("Jump") && coll.IsTouchingLayers(ground))
        {
            jump();
        }
        if (Input.GetButtonDown("Crouch") && circle.IsTouchingLayers(ground))
        {
            circle.enabled = false;
            state = State.Crouch; 

        }
        else if (Input.GetButtonDown("Crouch") && coll.IsTouchingLayers(ground))
        {
            circle.enabled = false;
            state = State.Crouch;
        }
        else if (Input.GetButtonUp("Crouch") && coll.IsTouchingLayers(ground))
        {
            circle.enabled = true;
            state = State.idle;
        }

    }
    private void jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpforce);
        state = State.jumping;
        isjumping = true;
    }
    private void AnimationState()
    {
        if (state == State.Crouch || circle.IsTouchingLayers(ground))
            return;
        if (state == State.jumping)
        {
            if (rb.linearVelocityY < .3f)
            {
                state = State.falling;
            }
        }
        else if (state == State.falling)
        {
            if (coll.IsTouchingLayers(ground))
            {
                state = State.idle;
                isjumping = false;
            }
        }
        else if (state == State.Hurt)
        {
            if (Mathf.Abs(rb.linearVelocityX) < .1f){
                state = State.idle;
            }
        }
        else if (Mathf.Abs(rb.linearVelocityX)> 2f)
        {
            state = State.running;
        }
        else
        {
            state = State.idle;
        }
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "collectable")
        {
            Destroy(collision.gameObject);
            cherries += 1;
            cherrytxt.text = cherries.ToString();
        }
        if (collision.tag == "WINNABLE")
        {
            Destroy(collision.gameObject);
        }
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "enemies")
        { 
            ENEMY ENEMY = other.gameObject.GetComponent<ENEMY>();
            if (state == State.falling)
            {
                ENEMY.jumpedon();
                jump();
                cherries += 1;
                cherrytxt.text = cherries.ToString();
            }
            else
            {
                state = State.Hurt;
                if (other.gameObject.transform.position.x > transform.position.x)
                {
                    rb.linearVelocity = new Vector2(-hurtforce, rb.linearVelocityY);
                    health -= 10;
                    Healthtxt.text = health.ToString();
                }
                else
                {
                    rb.linearVelocity = new Vector2(hurtforce, rb.linearVelocityY);
                    health -= 10;
                    Healthtxt.text = health.ToString();
                }
            }
        }
    }
    
            
    
}
    
