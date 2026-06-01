using UnityEngine;

public class gamewin : MonoBehaviour
{
    public LOGIC_MANAGER Logic;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LOGIC_MANAGER>();
    }

    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Logic.gamewin();
        }
    }
}
