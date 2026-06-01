using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class fallbox : MonoBehaviour
{
    public LOGIC_MANAGER Logic;
    public void Start()
    {
        Logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LOGIC_MANAGER>();

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Logic.gameover();
        }
    }

}
