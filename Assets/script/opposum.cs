using Unity.VisualScripting;
using UnityEngine;

public class opposum : ENEMY
{
    [SerializeField] private float leftcap;
    [SerializeField] private float rightcap;
    [SerializeField] private float walkspeed = 3f;
    private Collider2D coll;
    private bool facingleft = true;
    [SerializeField] private LayerMask ground;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        coll = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
     if (Time.deltaTime != 0)
        {
            Move();
        }   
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
                    rb.linearVelocity = new Vector2(-walkspeed, 0);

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
                    rb.linearVelocity = new Vector2(walkspeed, 0);
                }

            }

            else
            {
                facingleft = true;
            }
        }
        
    }
}
