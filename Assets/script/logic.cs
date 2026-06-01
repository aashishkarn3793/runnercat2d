using UnityEngine;
using UnityEngine.SceneManagement;

public class logic : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void startgame()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
    }
    // Update is called once per frame
    public void level2()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 2);
    }
}
