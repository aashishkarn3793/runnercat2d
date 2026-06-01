using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LOGIC_MANAGER : MonoBehaviour
{
    public GameObject gameoverscreen;
    public GameObject gamewinscreen;
    public static LOGIC_MANAGER Instance; 
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
  
    public void restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void gameover()
    {
        gameoverscreen.SetActive(true);
    }
    public void gamewin()
    {
        gamewinscreen.SetActive(true);
    }
    public void homescreen()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex -2);
    }
    public void Loadscene(string home)
    {
        SceneManager.LoadSceneAsync(home);
    }
}
