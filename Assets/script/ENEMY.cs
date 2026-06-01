using UnityEngine;

public class ENEMY : MonoBehaviour
   
{
    protected Animator anim;
    protected Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void jumpedon()
    {
        anim.SetTrigger("death");
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
    }
    private void death()
    {
        Destroy(this.gameObject);
    }
}
