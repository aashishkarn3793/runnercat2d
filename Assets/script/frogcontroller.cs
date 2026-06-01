using UnityEngine;

public class frogcontroller : ENEMY
{
    [SerializeField] private float leftcap;
    [SerializeField] private float rightcap;

    [SerializeField] private float jumplength = 3f;
    [SerializeField] private float jumpheight = 2f;
    [SerializeField] private LayerMask ground;

    private Collider2D coll;
    
    private bool facingleft = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        coll = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (anim.GetBool("Jumping"))
        {
            if (rb.linearVelocity.y < 0.1)
            {
                anim.SetBool("Falling",true);
                anim.SetBool("Jumping", false);
            }
        }
        if (coll.IsTouchingLayers(ground)&& anim.GetBool("Falling"))
        {
            anim.SetBool("Falling", false);
        }
        transform.rotation = new Quaternion(0, 0, 0, 0);
    }
    private void Move()
    {

        if (facingleft)
        {
            if (transform.position.x > leftcap)
            {
                if (transform.localScale.x != 1)
                {
                    transform.localScale = new Vector3(1, 1, 1);
                }
                if (coll.IsTouchingLayers(ground))
                {
                    rb.linearVelocity = new Vector2(-jumplength, jumpheight);
                    anim.SetBool("Jumping", true);
                }
            }
            else
            {
                facingleft = false;
            }
        }
        else
        {
            if (transform.position.x < rightcap)
            {
                if (transform.localScale.x != -1)
                {
                    transform.localScale = new Vector3(-1, 1, 1);
                }
                if (coll.IsTouchingLayers(ground))
                {
                    rb.linearVelocity = new Vector2(jumplength, jumpheight);
                    anim.SetBool("Jumping", true);
                }
            }

            else
            {
                facingleft = true;
            }
            
        }

       
    }
    
}
